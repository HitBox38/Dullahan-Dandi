using System;
using System.Collections.Generic;
using UnityEngine;

public class BountyBoard : MonoBehaviour
{
    public List<BountySO> bountiesToShow { get; private set; } = new();

    [Header("Bounties")]
    [SerializeField] private List<BountySO> bounties;
    [SerializeField] private int bountiesAmount = 3;

    [Header("Modifiers")]
    [SerializeField] private List<BountyModifierSO> bountyModifiers;
    //[SerializeField] private int maxModifiersPerBounty = 2;

    [Header("Targets Name")]
    [SerializeField] private List<string> targetNames;

    private void Awake()
    {
        List<BountySO> availableBounties = new(bounties);
        for (int i = 0; i < bountiesAmount; i++)
        {
            float bountyChance = UnityEngine.Random.Range(0, 100);

            int bountyIndex = UnityEngine.Random.Range(0, availableBounties.Count);
            BountySO bounty = availableBounties[bountyIndex];

            // while it has no chance to appear roll again to fill 3 bounties
            while (bounty.bountyChancesToAppear < bountyChance)
            {
                bountyChance = UnityEngine.Random.Range(0, 100);
                bountyIndex = UnityEngine.Random.Range(0, availableBounties.Count);
                bounty = availableBounties[bountyIndex];
            }

            availableBounties.Remove(bounty);

            int modifierAmount = UnityEngine.Random.Range(bounty.minModifierAmount, bounty.maxModifierAmount + 1);
            List<BountyModifierSO> modifiers = new();
            List<BountyModifierSO> availableModifiers = new(bountyModifiers);
            for (int j = 0; j < modifierAmount; j++)
            {
                float modifierChance = UnityEngine.Random.Range(0, 100);

                int modifierIndex = UnityEngine.Random.Range(0, availableModifiers.Count);
                BountyModifierSO randomModifier = availableModifiers[modifierIndex];

                while (randomModifier.modifierChancesToAppear < modifierChance)
                {
                    modifierChance = UnityEngine.Random.Range(0, 100);
                    modifierIndex = UnityEngine.Random.Range(0, availableModifiers.Count);
                    randomModifier = availableModifiers[modifierIndex];
                }
                availableModifiers.Remove(randomModifier);

                modifiers.Add(randomModifier);
            }
            bounty.SetModifiers(modifiers);
            bounty.target = GenerateTargetName();
            bountiesToShow.Add(bounty);
        }
    }
    private string GenerateTargetName()
    {
        int rng = UnityEngine.Random.Range(0, targetNames.Count - 1);
        string result = targetNames[rng];
        targetNames.Remove(result);
        return result;
    }
}
