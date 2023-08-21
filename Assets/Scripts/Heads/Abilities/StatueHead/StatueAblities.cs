using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[System.Serializable]
public class StatueAblities : HeadAbilityBase
{
    public static event Action<List<PlayerStatsType>, float> OnPassiveEffect;

    [SerializeField] private List<PlayerStatsType> statsToEffect;

    protected override void ActiveAbility()
    {
        // throw mechanic
    }

    protected override void PassiveAbility()
    {
        // adds toughness
        OnPassiveEffect?.Invoke(statsToEffect, passiveAbilityPower);
    }

}
