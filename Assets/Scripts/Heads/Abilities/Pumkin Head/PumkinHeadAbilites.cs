using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using DG.Tweening;

public class PumkinHeadAbilites : HeadAbilityBase
{
    private event Action OnEnableHead;

    public static Action<float> OnGivePlayerHealth;

    [Space(10)]
    [Header("Skull Head Properties")]
    [Header("Passive Ability")]
    [Header("Active Ability")]
    [SerializeField] private float activeStayTime = 1.5f;
    [SerializeField] private float maxColliderRadius = 2;
    [SerializeField] private float startColliderRadius = .1f;
    [SerializeField] private GameObject abilityCollider;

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
        abilityCollider.SetActive(true);
        abilityCollider.transform.DOScaleX(maxColliderRadius, vinesActiveTime); // only scaling sidewards not upwards
        abilityCollider.transform.DOScaleZ(maxColliderRadius, vinesActiveTime);
        yield return new WaitForSeconds(activeTime);
        abilityCollider.transform.DOScaleX(startColliderRadius, 0);
        abilityCollider.transform.DOScaleZ(startColliderRadius, 0);
        abilityCollider.SetActive(false);
        activeCoroutine = null;
    }

    protected override void PassiveAbility(bool activatePassive)
    {
        if(activatePassive)
        {
            PlayerAttack.OnEnemyHit += PassiveGivesHealth;

            if(!playerTransform)
            {
                playerTransform = transform.parent.parent;
                playerHealthManager = playerTransform.GetComponent<PlayerHealthManager>();
            }

            foreach(PlayerStat stat in playerTransform.GetComponent<PlayerStatsManager>().AllPlayerStats)
            {
                if(stat.statType == PlayerStatsType.Wits)
                {
                    vinesActiveTime = activeStartTime + stat.statValue / 5;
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
                witsStatValue = stat.statValue;
            }
            else if(stat.statType == PlayerStatsType.Power)
            {
                powerStatValue = stat.statValue;
            }
        }
        float healthToGive = damage / powerStatValue + witsStatValue / 10;

        OnGivePlayerHealth?.Invoke(healthToGive);
    }
}
