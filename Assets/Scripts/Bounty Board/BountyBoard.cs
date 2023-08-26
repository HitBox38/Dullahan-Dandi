using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class BountyBoard : MonoBehaviour
{
    public List<BountySO> bountiesToShow {get; private set;} = new();

    [Header("Bounties")]
    [SerializeField] private List<BountySO> bounties;
    [SerializeField] private int bountiesAmount = 3;

    [Header("Modifiers")]
    [SerializeField] private List<BountyModifierSO> bountyModifiers;
    //[SerializeField] private int maxModifiersPerBounty = 2;

    private void Awake() 
    {
        List<BountySO> availableBounties = bounties;
        for(int i = 0; i < bountiesAmount; i++)
        {
            float bountyChance = UnityEngine.Random.Range(0, 100);

            int bountyIndex = UnityEngine.Random.Range(0, availableBounties.Count - 1);
            BountySO bounty = availableBounties[bountyIndex];
            
            // while it has no chance to appear roll again to fill 3 bounties
            while(bounty.bountyChancesToAppear < bountyChance)
            {
                bountyChance = UnityEngine.Random.Range(0, 100);
                bountyIndex = UnityEngine.Random.Range(0, availableBounties.Count - 1);
                bounty = availableBounties[bountyIndex];
            }
            
            availableBounties.Remove(bounty);

            int modifierAmount = UnityEngine.Random.Range(bounty.minModifierAmount, bounty.maxModifierAmount);
            List<BountyModifierSO> modifiers = new();
            List<BountyModifierSO> availableModifiers = bountyModifiers;
            for(int j = 0; j < modifierAmount; j++)
            {
                float modifierChance = UnityEngine.Random.Range(0, 100);

                int modifierIndex = UnityEngine.Random.Range(0, availableModifiers.Count - 1);
                BountyModifierSO randomModifier = availableModifiers[modifierIndex];

                while(randomModifier.modifierChancesToAppear < modifierChance)
                {
                    modifierChance = UnityEngine.Random.Range(0, 100);
                    modifierIndex = UnityEngine.Random.Range(0, availableModifiers.Count - 1);
                    randomModifier = availableModifiers[modifierIndex];
                }
                availableModifiers.Remove(randomModifier);
                
                modifiers.Add(randomModifier);
            }
            
            bounty.SetModifiers(modifiers);
            bountiesToShow.Add(bounty);
        }
    }
}
