using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ModifierType
{
    EnemyStat,
    EnemySpawnRate,
    // traps?
}

[CreateAssetMenu(fileName = "BountyModifier", menuName = "ScriptableObjects/BountyModifier")]
public class BountyModifierSO : ScriptableObject
{
    public string modifierName;
    public string modifierDescription;
    public float modifierVariable;
    public ModifierType modifierType;
    [Range(0f, 100f)] public float modifierChancesToAppear;
}
