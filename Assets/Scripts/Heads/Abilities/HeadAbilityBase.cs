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
    [SerializeField] protected Head headParent;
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

    public int GetUpgradeCost => upgradeCost;
    public float GetUpgradeCostMultiplier => upgradeCostMultiplier;
    public string GetPassiveAbilityDescription => passiveAbilityDescription;
    public string GetActiveAbilityDescription => activeAbilityDescription;

    private void Awake()
    {
        RunsManager.OnModifierForHead += AddBountyModifiers;
        headParent.OnHeadEquipped += ActivatePassive;
    }

    private void OnDestroy()
    {
        RunsManager.OnModifierForHead -= AddBountyModifiers;
        headParent.OnHeadEquipped -= ActivatePassive;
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
            activeAbilityPower *= modifier.modifierValue;
            passiveAbilityPower *= modifier.modifierValue;
        }
    }

    private void UseActive()
    {
        ActiveAbility();
    }

    private void ActivatePassive()
    {
        PassiveAbility();
    }

    protected virtual void ActiveAbility()
    {

    }

    protected virtual void PassiveAbility()
    {
        
    }
}
