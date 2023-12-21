using System.Collections;
using UnityEngine;
using System;
using DG.Tweening;

public class PumkinHeadAbilites : HeadAbilityBase
{
    private event Action OnEnableHead;

    public static event Action<float> OnGivePlayerHealth;

    public static event Action<Enemy, Vector3> OnPumkinHit;

    [Space(10)]
    [Header("Skull Head Properties")]
    [Header("Passive Ability")]
    [Header("Active Ability")]
    [SerializeField] private float activeStayTime = 1.5f;
    [SerializeField] private float maxColliderRadius = 2;
    [SerializeField] private float startColliderRadius = .1f;
    [SerializeField] private GameObject abilityCollider;
    [SerializeField] private LayerMask enemiesLayer;

    private Coroutine activeCoroutine = null;
    private float vinesActiveTime = 0;
    private PlayerHealthManager playerHealthManager;

    private void OnEnable()
    {
        OnEnableHead += StartTheStartFunction;
        OnEnableHead?.Invoke();
        OnEnableHead -= StartTheStartFunction;
        SceneController.OnSceneMove += SceneMoved;
    }

    private void OnDisable()
    {
        SceneController.OnSceneMove -= SceneMoved;
        PlayerAttack.OnEnemyHit -= PassiveGivesHealth;
    }

    private void SceneMoved(int i)
    {
        if (activeCoroutine != null) StopCoroutine(activeCoroutine);
    }

    private void StartTheStartFunction()
    {
        StartCoroutine(Start());
    }

    protected override IEnumerator Start()
    {
        StartCoroutine(base.Start());
        yield return new WaitForSeconds(PlayerDataManager.Instance.GetRecieverLoadDelay);
    }

    protected override void Update()
    {
        base.Update();
    }

    protected override void ActiveAbility(bool releasedButton)
    {
        if (releasedButton)
        {
            activeCoroutine ??= StartCoroutine(ActiveAbilityCor());
        }
    }

    private IEnumerator ActiveAbilityCor()
    {
        transform.SetParent(null);
        abilityCollider.SetActive(true);
        abilityCollider.transform.DOScale(maxColliderRadius, vinesActiveTime);
        MakeSound("PumkinActivation");
        // abilityCollider.transform.DOScaleZ(maxColliderRadius, vinesActiveTime);
        Collider[] enemiesCollided = Physics.OverlapSphere(abilityCollider.transform.position, maxColliderRadius + .15f, enemiesLayer);
        if(enemiesCollided.Length > 0)
        {
            foreach(Collider c in enemiesCollided)
            {
                Vector3 impactDir = c.transform.position - abilityCollider.transform.position;
                OnPumkinHit?.Invoke(c.GetComponent<Enemy>(), impactDir.normalized * 5);
                MakeSound("PumkinHit");
            }
        }
        yield return new WaitForSeconds(activeTime);
        abilityCollider.transform.DOScale(startColliderRadius, 0);
        // abilityCollider.transform.DOScaleZ(startColliderRadius, 0);
        abilityCollider.SetActive(false);
        transform.SetParent(playerTransform.GetChild(0).GetChild(2), false);
        transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        activeCoroutine = null;
    }

    protected override void PassiveAbility(bool activatePassive)
    {
        if(activatePassive)
        {
            PlayerAttack.OnEnemyHit += PassiveGivesHealth;

            if(!playerTransform)
            {
                playerTransform = transform.parent.parent.parent;
                playerHealthManager = playerTransform.GetComponent<PlayerHealthManager>();
            }

            foreach(PlayerStat stat in playerTransform.GetComponent<PlayerStatsManager>().AllPlayerStats)
            {
                if(stat.statType == PlayerStatsType.Wits)
                {
                    vinesActiveTime = stat.StatValue * activeGrowTimeMultiplier;
                    activeTime = vinesActiveTime + activeStayTime;
                }
            }
        }
        else
        {
            PlayerAttack.OnEnemyHit -= PassiveGivesHealth;
        }
    }

    private void PassiveGivesHealth(Enemy enemy, float damage, Vector3 impact, Transform player)
    {
        float witsStatValue = 0;
        float powerStatValue = 0;
        foreach(PlayerStat stat in playerTransform.GetComponent<PlayerStatsManager>().AllPlayerStats)
        {
            if(stat.statType == PlayerStatsType.Wits)
            {
                witsStatValue = stat.StatValue;
            }
            else if(stat.statType == PlayerStatsType.Power)
            {
                powerStatValue = stat.StatValue;
            }
        }
        float healthToGive = damage / powerStatValue + witsStatValue / 10;

        OnGivePlayerHealth?.Invoke(healthToGive);
    }
}
