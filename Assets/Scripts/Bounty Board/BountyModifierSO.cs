using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class ModifierEffects
{
    public List<PlayerStatsType> playerModifierStatTypes = new();
    public List<EnemyStatType> enemyModifierStatTypes = new();
    public List<HeadAbilityModifier> headAbilityModifiers = new();
    // add more into it as the types increases
    public bool enemiesSpawnerModifier = false;
    public bool runsLengthModifier = false;
}

[CreateAssetMenu(fileName = "BountyModifier", menuName = "ScriptableObjects/BountyModifier")]
public class BountyModifierSO : ScriptableObject
{
    public string modifierName;
    public string modifierDescription;
    public float modifierVariable;
    public ModifierEffects modifierEffects = new();
    public Sprite modifierIcon;
    [Range(0f, 100f)] public float modifierChancesToAppear;
}
