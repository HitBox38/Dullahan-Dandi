using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using DG.Tweening;

public class SkullHeadAbilities : HeadAbilityBase
{
    public static event Action<List<PlayerStatsType>, float> OnPassiveEffect;
    public static event Action OnPassiveRevoke;
    public static event Action<Enemy, float, Transform> OnActiveHit;
    private event Action OnEnableHead;
    
    [Space(10)]
    [Header("Skull Head Properties")]
    [Header("Passive Ability")]
    [SerializeField] private List<PlayerStatsType> statsToEffect;
    [Header("Active Ability")]
    [SerializeField] private float activeDamageMultiplier = 0.25f;
    [SerializeField] private float activeStartTime = 2f;
    [SerializeField] private GameObject abilityCollider;

    private bool didActive = false;
    private float damageToGive = 0;
    private float activeTime = 2f;
    private Coroutine activeCoroutine = null;

    private void OnEnable()
    {
        OnEnableHead += StartTheStartFunction;
        OnEnableHead?.Invoke();
        OnEnableHead -= StartTheStartFunction;
        SceneController.OnSceneMove += SceneMoved;
        abilityCollider.GetComponent<ConeCollider>().OnEnemyCollided += OnEnemyEnter;
    }

    private void OnDisable()
    {
        SceneController.OnSceneMove -= SceneMoved;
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
        OnPassiveRevoke?.Invoke(); // remove previous buffs before initilaizing head
        yield return null;
    }

    protected override void Update()
    {
        base.Update();
    }

    private void OnEnemyEnter(Enemy enemy)
    {
        if(didActive)
        {
            OnActiveHit?.Invoke(enemy, damageToGive, playerTransform);
        }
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
        didActive = true;

        abilityCollider.SetActive(true);

        yield return new WaitForSeconds(activeTime);

        abilityCollider.SetActive(false);

        didActive = false;
        activeCoroutine = null;
    }

    protected override void PassiveAbility(bool activatePassive)
    {
        if(activatePassive)
        {
            if(!playerTransform) playerTransform = transform.parent.parent;
            OnPassiveEffect?.Invoke(statsToEffect, passiveAbilityPower);

            foreach(PlayerStat stat in playerTransform.GetComponent<PlayerStatsManager>().AllPlayerStats)
            {
                if(stat.statType == PlayerStatsType.Power)
                {
                    damageToGive = stat.statValue / 10 * activeAbilityPower * activeDamageMultiplier;
                }
                if(stat.statType == PlayerStatsType.Wits)
                {
                    activeTime = activeStartTime + stat.statValue / 5;
                }
            }
        }
        else
        {
            OnPassiveRevoke?.Invoke();
        }
    }
}
