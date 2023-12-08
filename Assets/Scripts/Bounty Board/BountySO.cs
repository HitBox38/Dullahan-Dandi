using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Bounty", menuName = "ScriptableObjects/Bounty")]
public class BountySO : ScriptableObject
{
    public string bountyName;
    public string bountyDescription;
    [Range(0f, 100f)] public float bountyChancesToAppear;
    public int minModifierAmount;
    public int maxModifierAmount;
    public int coinsReward;
    public List<BountyModifierSO> allBountyModifiers = new();
    public List<BountyModifierSO> bountyPredefinedModifiers = new();
    public List<BountyModifierSO> bountyModifiers = new();
    public int huntDifficulty;
    public int huntLength;

    public void SetModifiers(List<BountyModifierSO> modifiers)
    {
        allBountyModifiers = new();
        bountyModifiers = modifiers;
        if(bountyModifiers.Count > 0) allBountyModifiers.AddRange(bountyModifiers);
        if(bountyPredefinedModifiers.Count > 0) allBountyModifiers.AddRange(bountyPredefinedModifiers);
    }
}
