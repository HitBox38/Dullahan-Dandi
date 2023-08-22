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
    protected Head headParent;
    protected bool activatedPassive = false;

    public int GetUpgradeCost => upgradeCost;
    public float GetUpgradeCostMultiplier => upgradeCostMultiplier;
    public string GetPassiveAbilityDescription => passiveAbilityDescription;
    public string GetActiveAbilityDescription => activeAbilityDescription;

    private void Awake()
    {
        headParent = GetComponent<Head>();
        RunsManager.OnModifierForHead += AddBountyModifiers;
        headParent.OnHeadUseActive += UseActive;
    }

    private void OnDestroy()
    {
        RunsManager.OnModifierForHead -= AddBountyModifiers;
        headParent.OnHeadUseActive -= UseActive;
    }

    private void AddBountyModifiers(List<HeadAbilityModifier> modifiers)
    {
        abilityModifiers = modifiers;
    }

    private IEnumerator Start()
    {
        yield return new WaitForSeconds(PlayerDataManager.Instance.GetRecieverLoadDelay);
        activeAbilityPower = activeAbilityStartPower;
        passiveAbilityPower = passvieAbilityStartPower;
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

    private void Update()
    {
        if(headParent.IsHeadEquipped && !activatedPassive)
        {
            activatedPassive = true;
            TogglePassive(activatedPassive);
        }
        else if(!headParent.IsHeadEquipped && activatedPassive)
        {
            activatedPassive = false;
            TogglePassive(activatedPassive);
        }
    }

    private void UseActive(bool releasedButton)
    {
        ActiveAbility(releasedButton);
    }

    private void TogglePassive(bool activatePassive)
    {
        PassiveAbility(activatePassive);
    }

    protected virtual void ActiveAbility(bool releasedButton)
    {
        
    }

    protected virtual void PassiveAbility(bool activatePassive)
    {
        
    }
}
