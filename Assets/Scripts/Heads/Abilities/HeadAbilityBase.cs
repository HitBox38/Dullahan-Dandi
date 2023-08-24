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

    public int AbilityLevel {get; protected set;} = 1;

    protected float activeAbilityPower = 0;
    protected float passiveAbilityPower = 0;
    protected Head _currentHead;
    protected bool activatedPassive = false;
    protected Transform playerTransform;

    public int GetUpgradeCost => upgradeCost;
    public float GetUpgradeCostMultiplier => upgradeCostMultiplier;
    public string GetPassiveAbilityDescription => passiveAbilityDescription;
    public string GetActiveAbilityDescription => activeAbilityDescription;

    protected void Awake()
    {
        _currentHead = GetComponent<Head>();
        RunsManager.OnModifierForHead += AddBountyModifiers;
        _currentHead.OnHeadUseActive += UseActive;
    }

    protected void OnDestroy()
    {
        RunsManager.OnModifierForHead -= AddBountyModifiers;
        _currentHead.OnHeadUseActive -= UseActive;
    }

    protected void AddBountyModifiers(List<HeadAbilityModifier> modifiers)
    {
        abilityModifiers = modifiers;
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
        if(_currentHead.IsHeadEquipped) ActiveAbility(releasedButton);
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
}
