using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum BuffRarity
{
    Normal,
    Rare,
    Epic,
    Legendary
}

[CreateAssetMenu(fileName = "PlayerStatBuff", menuName = "ScriptableObjects/PlayerStatBuff")]
public class PlayerStatBuffSO : ScriptableObject
{
    public string buffName;
    public string buffDescription;
    public BuffRarity buffRarity;
    public List<PlayerStatModifier> buffStats;
}
