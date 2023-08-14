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
        for(int i = 0; i < bountiesAmount; i++)
        {
            float bountyChance = UnityEngine.Random.Range(0, 100);

            int bountyIndex = UnityEngine.Random.Range(0, bountiesAmount);
            BountySO bounty = bounties[bountyIndex];

            while(bounty.bountyChancesToAppear < bountyChance)
            {
                bountyChance = UnityEngine.Random.Range(0, 100);
                bountyIndex = UnityEngine.Random.Range(0, bountiesAmount);
                bounty = bounties[bountyIndex];
            }

            int modifierAmount = UnityEngine.Random.Range(bounty.minModifierAmount, bounty.maxModifierAmount);
            List<BountyModifierSO> modifiers = new();
            for(int j = 0; j < modifierAmount; j++)
            {
                float modifierChance = UnityEngine.Random.Range(0, 100);

                int modifierIndex = UnityEngine.Random.Range(0, bountyModifiers.Count);
                BountyModifierSO randomModifier = bountyModifiers[modifierIndex];

                while(randomModifier.modifierChancesToAppear < modifierChance)
                {
                    modifierChance = UnityEngine.Random.Range(0, 100);
                    modifierIndex = UnityEngine.Random.Range(0, bountyModifiers.Count);
                    randomModifier = bountyModifiers[modifierIndex];
                }

                modifiers.Add(randomModifier);
            }
            
            bounty.SetModifiers(modifiers);
            bountiesToShow.Add(bounty);
        }
    }
}
