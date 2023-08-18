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

[System.Serializable]
public class StatBuff
{
    public PlayerStatsType buffStatType;
    public float buffAmount;
    public int buffSceneSurvivingAmount;
    public int BuffReceiveSceneIndex;
}

public class PlayerStatsManager : MonoBehaviour
{
    
    public event Action<PlayerStat> OnPlayerStatChange;

    public static event Action<List<PlayerStat>> OnPlayerStatNeedSave;

    public List<PlayerStat> AllPlayerStats {get; private set;}

    [Header("Stats")]
    [SerializeField] private PlayerStat powerStatData;
    [SerializeField] private PlayerStat nimblenessStatData;
    [SerializeField] private PlayerStat witsStatData;
    [SerializeField] private PlayerStat toughnessStatData;

    private int sceneCounter = 0;
    private SceneController sc;

    private void Awake()
    {
        // events
        PlayerDataManager.OnGameLoadedPlayerData += LoadStats;
        PlayerDataManager.OnGameLoadedNewScene += LoadStats;
        DialogNPC.OnNpcGiveBlessing += PlayerRecieveBuff;
    }

    private void OnDestroy()
    {
        PlayerDataManager.OnGameLoadedPlayerData -= LoadStats;
        PlayerDataManager.OnGameLoadedNewScene -= LoadStats;
        DialogNPC.OnNpcGiveBlessing -= PlayerRecieveBuff;
    }
    
    private void LoadStats(PlayerData data)
    {
        AllPlayerStats = data.allPlayerStats;
        if(AllPlayerStats == null) return;
        foreach(PlayerStat stat in AllPlayerStats)
        {
            // if(stat.activeBuffs.Count <= 0) continue;
            // initialize the stat for other scripts on the player
            OnPlayerStatChange?.Invoke(stat);
            // making sure we see the stat in the inspector
            switch(stat.statType)
            {
                case PlayerStatsType.Power:
                    powerStatData = stat;
                    break;
                case PlayerStatsType.Nimbleness:
                    nimblenessStatData = stat;
                    break;
                case PlayerStatsType.Wits:
                    witsStatData = stat;
                    break;
                case PlayerStatsType.Toughnesss:
                    toughnessStatData = stat;
                    break;
            }
        }
        sceneCounter++;
    }

    private IEnumerator Start()
    {
        sc = PlayerDataManager.Instance.GetComponent<SceneController>();
        // save data between scenes
        // PlayerDataManager dataManager = FindObjectOfType<PlayerDataManager>();
        // if(dataManager.GetSavedPlayerData != null)
        // {
        //     AllPlayerStats = FindObjectOfType<PlayerDataManager>().GetSavedPlayerData.allPlayerStats;
        // }
        // else InitializeStatsData();
        yield return new WaitForSeconds(PlayerDataManager.Instance.GetRecieverLoadDelay); // making sure everything loaded before we initialize the data
        if(AllPlayerStats == null) InitializeStatsData();
    }

    private void InitializeStatsData()
    {
        AllPlayerStats ??= new()
            {
                powerStatData,
                nimblenessStatData,
                witsStatData,
                toughnessStatData
            };
        foreach(PlayerStat stat in AllPlayerStats)
        {
            // initialize the stat for other scripts on the player
            OnPlayerStatChange?.Invoke(stat);
        }
        // OnPlayerStatNeedSave?.Invoke(AllPlayerStats);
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
                    OnPlayerStatChange?.Invoke(stat);
                }
            }
        }
        OnPlayerStatNeedSave?.Invoke(AllPlayerStats);
    }
}
