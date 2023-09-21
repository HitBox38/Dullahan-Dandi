using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class SkullHeadAbilities : HeadAbilityBase
{
    public static event Action<List<PlayerStatsType>, float> OnPassiveEffectIntenral;
    public static event Action OnPassiveRevokeInternal;
    public static event Action<Enemy, float, Transform, float> OnActiveHit;
    private event Action OnEnableHead;
    
    [Space(10)]
    [Header("Skull Head Properties")]
    [Header("Passive Ability")]
    [SerializeField] private List<PlayerStatsType> statsToEffect;
    [Header("Active Ability")]
    [SerializeField] private float activeDamageMultiplier = 0.25f;
    [SerializeField] private float activeEffectionTime = 1.5f;
    [SerializeField] private GameObject abilityCollider;

    private bool didActive = false;
    private float damageToGive = 0;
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
        OnPassiveRevokeInternal?.Invoke(); // remove previous buffs before initilaizing head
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
            OnActiveHit?.Invoke(enemy, damageToGive, playerTransform, activeEffectionTime);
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
            OnPassiveEffectIntenral?.Invoke(statsToEffect, passiveAbilityPower);

            foreach(PlayerStat stat in playerTransform.GetComponent<PlayerStatsManager>().AllPlayerStats)
            {
                if(stat.statType == PlayerStatsType.Power)
                {
                    damageToGive = stat.statValue / 25 * activeAbilityPower * activeDamageMultiplier;
                }
                if(stat.statType == PlayerStatsType.Wits)
                {
                    activeTime = activeGrowTimeMultiplier + stat.statValue / 5;
                }
            }
        }
        else
        {
            OnPassiveRevokeInternal?.Invoke();
        }
    }
}
