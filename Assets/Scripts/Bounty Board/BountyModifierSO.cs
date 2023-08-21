using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;

[System.Serializable]
public class ModifierEffects
{
    public List<PlayerStatsType> playerModifierStatTypes;
    public List<EnemyStatType> enemyModifierStatTypes;
    public List<HeadAbilityModifier> headAbilityModifiers;
    // add more into it as the types increases
}

[CreateAssetMenu(fileName = "BountyModifier", menuName = "ScriptableObjects/BountyModifier")]
public class BountyModifierSO : ScriptableObject
{
    public string modifierName;
    public string modifierDescription;
    public float modifierVariable;
    public ModifierEffects modifierEffects;
    [Range(0f, 100f)] public float modifierChancesToAppear;
}
