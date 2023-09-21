using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public enum HeadAbilityType
{
    Active,
    Passive
}

[System.Serializable]
public class HeadAbilityModifier
{
    public float modifierValue;
    public int modifierRecieveSceneIndex;
    public int modifierSceneSurvivingAmount;
    public HeadAbilityType modifierAbilityType;
}

[RequireComponent(typeof(Head))]
public class HeadAbilityBase : MonoBehaviour
{
    public static event Action<List<PlayerStatsType>, float> OnPassiveEffect;
    public static event Action OnPassiveRevoked;
    public static event Action OnHeadUsed;

    [Header("Ablity Properties")]
    [SerializeField] protected int upgradeCost;
    [SerializeField] protected float upgradeCostMultiplier;
    [SerializeField] protected List<HeadAbilityModifier> abilityModifiers;
    [Header("Passive Ability")]
    [SerializeField] protected string passiveAbilityDescription;
    [SerializeField] protected float passiveAbilityMaxPower = 2;
    [SerializeField] protected float passvieAbilityStartPower = 2;
    [Header("Active Ability")]
    [SerializeField] protected string activeAbilityDescription;
    [SerializeField] protected float activeAbilityMaxPower = 2;
    [SerializeField] protected float activeAbilityStartPower = 2;
    [SerializeField] protected float activeAbilityReloadTime = 2;
    [SerializeField] protected float activeGrowTimeMultiplier = 2f;

    public int AbilityLevel {get; protected set;} = 1;

    protected float activeAbilityPower = 0;
    protected float passiveAbilityPower = 0;
    protected Head _currentHead;
    protected bool activatedPassive = false;
    protected Transform playerTransform;
    protected bool activeReloaderBoolean = false;
    protected float activeTime = 2f;

    public float GetActiveTime => activeTime;
    public float GetActiveReloaderTime => activeAbilityReloadTime / AbilityLevel;
    public int GetUpgradeCost => upgradeCost;
    public float GetUpgradeCostMultiplier => upgradeCostMultiplier;
    public string GetPassiveAbilityDescription => passiveAbilityDescription;
    public string GetActiveAbilityDescription => activeAbilityDescription;

    protected void Awake()
    {
        _currentHead = GetComponent<Head>();
        RunsManager.OnModifierForHead += AddBountyModifiers;
        _currentHead.OnHeadUseActive += UseActive;
        StatueAblities.OnPassiveEffectIntenral += PassiveModifiersEffects;
        SkullHeadAbilities.OnPassiveEffectIntenral += PassiveModifiersEffects;
        StatueAblities.OnPassiveRevokeInternal += PassiveModifierRemove;
        SkullHeadAbilities.OnPassiveRevokeInternal += PassiveModifierRemove;
    }

    protected void OnDestroy()
    {
        RunsManager.OnModifierForHead -= AddBountyModifiers;
        _currentHead.OnHeadUseActive -= UseActive;
        StatueAblities.OnPassiveEffectIntenral -= PassiveModifiersEffects;
        SkullHeadAbilities.OnPassiveEffectIntenral -= PassiveModifiersEffects;
        StatueAblities.OnPassiveRevokeInternal -= PassiveModifierRemove;
        SkullHeadAbilities.OnPassiveRevokeInternal -= PassiveModifierRemove;
    }

    protected void AddBountyModifiers(List<HeadAbilityModifier> modifiers)
    {
        abilityModifiers = modifiers;
    }

    private void PassiveModifiersEffects(List<PlayerStatsType> types, float value)
    {
        OnPassiveEffect?.Invoke(types, value);
    }

    private void PassiveModifierRemove()
    {
        OnPassiveRevoked?.Invoke();
    }

    protected virtual IEnumerator Start()
    {
        activeAbilityPower = activeAbilityStartPower;
        passiveAbilityPower = passvieAbilityStartPower;
        yield return new WaitForSeconds(PlayerDataManager.Instance.GetRecieverLoadDelay);
        foreach(HeadAbilityModifier modifier in abilityModifiers)
        {
            if(modifier.modifierAbilityType == HeadAbilityType.Passive)
            {
                passiveAbilityPower *= modifier.modifierValue;
            }
            else if(modifier.modifierAbilityType == HeadAbilityType.Active)
            {
                activeAbilityPower *= modifier.modifierValue;
            }
        }

        passiveAbilityPower *= Mathf.Clamp(AbilityLevel, 1, 10);
        activeAbilityPower *= Mathf.Clamp(AbilityLevel, 1, 10);
    }

    protected virtual void Update()
    {
        if(_currentHead.IsHeadEquipped && !activatedPassive)
        {
            activatedPassive = true;
            StartCoroutine(TogglePassive(activatedPassive));
        }
        else if(!_currentHead.IsHeadEquipped && activatedPassive)
        {
            activatedPassive = false;
            StartCoroutine(TogglePassive(activatedPassive));
        }
    }

    protected void UseActive(bool releasedButton)
    {
        if(_currentHead.IsHeadEquipped && !activeReloaderBoolean) 
        { 
            ActiveAbility(releasedButton);
            StartCoroutine(ReloadActiveAbility(releasedButton));
            OnHeadUsed?.Invoke();
        }
    }

    protected IEnumerator TogglePassive(bool activatePassive)
    {
        yield return new WaitForSeconds(PlayerDataManager.Instance.GetRecieverLoadDelay);
        PassiveAbility(activatePassive);
    }

    protected virtual void ActiveAbility(bool releasedButton)
    {
        
    }

    protected virtual void PassiveAbility(bool activatePassive)
    {
        
    }

    protected IEnumerator ReloadActiveAbility(bool releasedButton)
    {
        if(!releasedButton) yield break;
        activeReloaderBoolean = true;
        yield return new WaitForSeconds(activeAbilityReloadTime / AbilityLevel + activeTime);
        activeReloaderBoolean = false;
    }
}
