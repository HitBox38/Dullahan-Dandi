using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class StatBuff
{
    public PlayerStatsType buffStatType;
    public float buffAmount;
    public int buffSceneSurvivingAmount;
    public int BuffReceiveSceneIndex {get; set;} = 0;
}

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
    public List<StatBuff> buffStats;
}
