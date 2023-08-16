using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public enum PlayerStatsType
{
    Power,
    Nimbleness,
    Wits,
    Toughnesss
}

[System.Serializable]
public class PlayerStat
{
    public PlayerStatsType statType;
    public float statValue = 0;
    public float statMaxValue = 0;
    public List<StatBuff> activeBuffs;
}

public class PlayerStatsManager : MonoBehaviour
{
    
    public static event Action<PlayerStat> OnPlayerRecieveBuff;
    public List<PlayerStat> AllPlayerStats {get; private set;} = new();

    [Header("Stats")]
    // [SerializeField] private float powerStatBaseValue = 15;
    // [SerializeField] private float powerStatMaxValue = 500;
    // [SerializeField] private float nimblenessStatBaseValue = 15;
    // [SerializeField] private float nimblenessStatMaxValue = 50;
    // [SerializeField] private float witsStatBaseValue = 15;
    // [SerializeField] private float witsStatMaxValue = 100;
    // [SerializeField] private float toughnessStatBaseValue = 15;
    // [SerializeField] private float toughnessStatMaxValue = 1000;
    [SerializeField] private PlayerStat powerStatData;
    [SerializeField] private PlayerStat nimblenessStatData;
    [SerializeField] private PlayerStat witsStatData;
    [SerializeField] private PlayerStat toughnessStatData;

    private int sceneCounter = 0;
    private SceneController sc;

    // [Header("Buffs")]
    // [SerializeField] private PlayerStatBuffSO[] playerStatBuffs;

    private void Awake()
    {
        sc = FindObjectOfType<SceneController>();
        // events
        PlayerDataManager.OnGameLoadedPlayerData += LoadStats;
        DialogNPC.OnNpcGiveBlessing += PlayerRecieveBuff;
        // save data between scenes
        PlayerDataManager dataManager = FindObjectOfType<PlayerDataManager>();
        if(dataManager.GetSavedPlayerData != null)
            AllPlayerStats = FindObjectOfType<PlayerDataManager>().GetSavedPlayerData.allPlayerStats;
    }

    private void OnDestroy()
    {
         PlayerDataManager.OnGameLoadedPlayerData -= LoadStats;
         DialogNPC.OnNpcGiveBlessing -= PlayerRecieveBuff;
    }
    
    private void LoadStats(PlayerData data)
    {
        AllPlayerStats = data.allPlayerStats;
        sceneCounter++;
    }

    private void Start()
    {
        InitializeStatsData();
    }

    private void InitializeStatsData()
    {
        // PlayerStat powerStat = new();
        // PlayerStat nimblenessStat = new();
        // PlayerStat witsStat = new();
        // PlayerStat toughnessStat = new();

        // powerStat.statValue = powerStatBaseValue;
        // powerStat.statMaxValue = powerStatMaxValue;
        // nimblenessStat.statValue = nimblenessStatBaseValue;
        // nimblenessStat.statMaxValue = nimblenessStatMaxValue;
        // witsStat.statValue = witsStatBaseValue;
        // witsStat.statMaxValue = witsStatMaxValue;
        // toughnessStat.statValue = toughnessStatBaseValue;
        // toughnessStat.statMaxValue = toughnessStatMaxValue;

        // AllPlayerStats.Add(powerStat);
        // AllPlayerStats.Add(nimblenessStat);
        // AllPlayerStats.Add(witsStat);
        // AllPlayerStats.Add(toughnessStat);
        if(AllPlayerStats.Count <= 0)
        {
            AllPlayerStats.Add(powerStatData);
            AllPlayerStats.Add(nimblenessStatData);
            AllPlayerStats.Add(witsStatData);
            AllPlayerStats.Add(toughnessStatData);
        }
    }
    // private void PlayerRecieveBuff(PlayerStatsType buffType)
    // {
    //     PlayerStatBuffSO buff = null;
    //     foreach(PlayerStatBuffSO buffSO in playerStatBuffs)
    //     {
    //         if(buffSO.buffType == buffType)
    //         {
    //             buff = buffSO;
    //             break;
    //         }
    //     }
    //     foreach(PlayerStat stat in AllPlayerStats)
    //     {
    //         if(buff.buffType == stat.statType)
    //         {
    //             if(stat.statValue + buff.buffAmount <= stat.statMaxValue)
    //             {
    //                 stat.statValue += buff.buffAmount;
    //                 stat.activeBuffs.Add(buff);
    //             }
    //             break;
    //         }
    //     }
    // }

    private void PlayerRecieveBuff(PlayerStatBuffSO buffRecieved)
    {
        foreach(StatBuff statBuff in buffRecieved.buffStats)
        {
            statBuff.buffSceneSurvivingAmount = sc.GetCurrentSceneIndex;
            foreach(PlayerStat stat in AllPlayerStats)
            {
                if(stat.statType == statBuff.buffStatType)
                {
                    stat.statValue += statBuff.buffAmount;
                    stat.activeBuffs.Add(statBuff);
                }
            }
        }
    }
}
