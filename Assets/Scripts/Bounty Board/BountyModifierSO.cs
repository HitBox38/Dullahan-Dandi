using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BountyModifier", menuName = "ScriptableObjects/BountyModifier")]
public class BountyModifierSO : ScriptableObject
{
    public string modifierName;
    public string modifierDescription;
    public float modifierVariable;
    [Range(0f, 100f)] public float modifierChancesToAppear;
}
