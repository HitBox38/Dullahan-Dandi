using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[System.Serializable]
public enum PlayerStatsType
{
    Power,
    Nimbleness,
    Wits,
    Toughness
}

[System.Serializable]
public class PlayerStat
{
    public PlayerStatsType statType;
    public float statValue = 0;
    public float statBaseValue = 0;
    public float statMaxValue = 0;
    public float statMinValue = 1;
    //public List<StatBuff> activeBuffs;
    public List<PlayerStatModifier> activeModifiers;
}

// [System.Serializable]
// public class StatBuff
// {
//     public PlayerStatsType buffStatType;
//     public float buffAmount;
//     public int buffSceneSurvivingAmount;
//     public int BuffReceiveSceneCounter;
// }

public enum StatModifierType
{
    buffModifiers,
    BountyModifiers,
    HeadsModifiers,
    RewardModifers
}

[System.Serializable]
public class PlayerStatModifier
{
    public PlayerStatsType modifierStatType;
    public StatModifierType modifierType;
    public float modifierValue;
    public int modifierSceneSurvivingAmount;
    public int modifierSceneCounter;
    public PlayerStatModifier(StatModifierType modType, PlayerStatsType statType, float modValue, int modifierSurviving, int counter)
    {
        modifierType = modType;
        modifierStatType = statType;
        modifierValue = modValue;
        modifierSceneSurvivingAmount = modifierSurviving;
        modifierSceneCounter = counter;
    }
}

public class PlayerStatsManager : MonoBehaviour
{
    
    public event Action<PlayerStat> OnPlayerStatChange;

    public static event Action<List<PlayerStat>> OnPlayerStatNeedSave;

    public static event Action OnPlayerLoadedData;

    public List<PlayerStat> AllPlayerStats {get; private set;}

    [Header("Stats")]
    [SerializeField] private PlayerStat powerStatData;
    [SerializeField] private PlayerStat nimblenessStatData;
    [SerializeField] private PlayerStat witsStatData;
    [SerializeField] private PlayerStat toughnessStatData;

    private SceneController sc;
    private bool didLoadData = false;

    private void Awake()
    {
        // events
        PlayerDataManager.OnGameLoadedPlayerData += LoadStats;
        PlayerDataManager.OnGameLoadedNewSceneData += LoadStats;
        DialogNPC.OnNpcGiveBlessing += PlayerRecieveBuff;
        RunsManager.OnModifierForPlayer += GameRunsModifierEffectPlayer;
        HeadAbilityBase.OnPassiveEffect += HeadPassiveEffectPlayer;
        HeadAbilityBase.OnPassiveRevoked += HeadPassiveRevoked;
        Reward.OnRewardGiveEssence += PlayerUsedEssence;
        Reward.OnRewardGiveRandomBuff += PlayerGotRandomBuff;
    }

    private void OnDestroy()
    {
        PlayerDataManager.OnGameLoadedPlayerData -= LoadStats;
        PlayerDataManager.OnGameLoadedNewSceneData -= LoadStats;
        DialogNPC.OnNpcGiveBlessing -= PlayerRecieveBuff;
        RunsManager.OnModifierForPlayer -= GameRunsModifierEffectPlayer;
        HeadAbilityBase.OnPassiveEffect -= HeadPassiveEffectPlayer;
        HeadAbilityBase.OnPassiveRevoked -= HeadPassiveRevoked;
        Reward.OnRewardGiveEssence -= PlayerUsedEssence;
        Reward.OnRewardGiveRandomBuff -= PlayerGotRandomBuff;
    }

    private void LoadStats(PlayerData data)
    {
        AllPlayerStats = data.allPlayerStats;
        if(AllPlayerStats == null) return;
        foreach(PlayerStat stat in AllPlayerStats)
        {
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
                case PlayerStatsType.Toughness:
                    toughnessStatData = stat;
                    break;
            }
        }
        OnPlayerLoadedData?.Invoke();
        didLoadData = true;
    }

    private IEnumerator Start()
    {
        sc = PlayerDataManager.Instance.GetComponent<SceneController>();
        yield return new WaitForSeconds(PlayerDataManager.Instance.GetRecieverLoadDelay); // making sure everything loaded before we initialize the data
        if(AllPlayerStats == null) InitializeStatsData();
        else StartCoroutine(CheckForExpiredBuffsOrModifiers());
    }

    private IEnumerator CheckForExpiredBuffsOrModifiers()
    {
        while(!didLoadData)
        {
            yield return new WaitForEndOfFrame();
        }

        foreach(PlayerStat stat in AllPlayerStats)
        {
            if(stat.activeModifiers.Count > 0)
            {
                List<PlayerStatModifier> activeStatModifiers = new(stat.activeModifiers);
                // remove room rewards modifiers
                foreach(PlayerStatModifier modifier in activeStatModifiers)
                {
                     if(modifier.modifierType == StatModifierType.RewardModifers)
                    {
                        if(modifier.modifierSceneCounter != sc.GetCurrentSceneCounter)
                        {
                            // remove the buff effect
                            stat.statValue -= modifier.modifierValue;
                            stat.activeModifiers.Remove(modifier);
                            if(stat.statValue < stat.statMinValue) stat.statValue = stat.statMinValue;
                        }
                    }
                }
                // divide
                foreach(PlayerStatModifier modifier in activeStatModifiers)
                {
                    if(modifier.modifierType == StatModifierType.BountyModifiers)
                    {
                        if(modifier.modifierSceneCounter != sc.GetCurrentSceneCounter)
                        {
                            // remove modifier effect
                            stat.statValue /= modifier.modifierValue;
                            stat.activeModifiers.Remove(modifier);
                            if(stat.statValue < stat.statMinValue) stat.statValue = stat.statMinValue;
                        }
                    }
                }
                // minus
                foreach(PlayerStatModifier modifier in activeStatModifiers)
                {
                     if(modifier.modifierType == StatModifierType.buffModifiers || modifier.modifierType == StatModifierType.HeadsModifiers)
                    {
                        if(modifier.modifierSceneCounter + modifier.modifierSceneSurvivingAmount < sc.GetCurrentSceneCounter)
                        {
                            // remove the buff effect
                            stat.statValue -= modifier.modifierValue;
                            stat.activeModifiers.Remove(modifier);
                            if(stat.statValue < stat.statMinValue) stat.statValue = stat.statMinValue;
                        }
                    }
                }
            }

            OnPlayerStatChange?.Invoke(stat);
        }
        OnPlayerStatNeedSave?.Invoke(AllPlayerStats);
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
            stat.statValue = stat.statBaseValue;
            OnPlayerStatChange?.Invoke(stat);
        }
        // OnPlayerStatNeedSave?.Invoke(AllPlayerStats);
        OnPlayerLoadedData?.Invoke();
        didLoadData = true;
    }

    private void PlayerUsedEssence(PlayerStatsType type)
    {
        float value = 0;
        switch(type)
        {
            case PlayerStatsType.Power:
                value = 5;
                break;
            case PlayerStatsType.Nimbleness:
                value = 1;
                break;
            case PlayerStatsType.Wits:
                value = 5;
                break;
            case PlayerStatsType.Toughness:
                value = 10;
                break;
        }
        foreach(PlayerStat stat in AllPlayerStats)
        {
            if(stat.statType == type)
            {
                stat.activeModifiers.Add(new PlayerStatModifier(StatModifierType.RewardModifers, type, value, 0, sc.GetCurrentSceneCounter));
            }
        }
        StatsValueCalculator();
        OnPlayerStatNeedSave?.Invoke(AllPlayerStats);
    }

    private void PlayerGotRandomBuff(PlayerStatsType type)
    {
        float value = 0;
        switch(type)
        {
            case PlayerStatsType.Power:
                value = 15;
                break;
            case PlayerStatsType.Nimbleness:
                value = 3;
                break;
            case PlayerStatsType.Wits:
                value = 15;
                break;
            case PlayerStatsType.Toughness:
                value = 25;
                break;
        }
        foreach(PlayerStat stat in AllPlayerStats)
        {
            if(stat.statType == type)
            {
                stat.activeModifiers.Add(new PlayerStatModifier(StatModifierType.buffModifiers, type, value, 0, sc.GetCurrentSceneCounter));
            }
        }
        StatsValueCalculator();
        OnPlayerStatNeedSave?.Invoke(AllPlayerStats);
    }

    private void PlayerRecieveBuff(PlayerStatBuffSO buffRecieved)
    {
        foreach(PlayerStatModifier statBuff in buffRecieved.buffStats)
        {
            statBuff.modifierSceneCounter = sc.GetCurrentSceneCounter;
            foreach(PlayerStat stat in AllPlayerStats)
            {
                if(stat.statType == statBuff.modifierStatType)
                {
                    // stat.statValue += statBuff.buffAmount;
                    stat.activeModifiers.Add(statBuff);
                    // OnPlayerStatChange?.Invoke(stat);
                }
            }
        }
        StatsValueCalculator();
        OnPlayerStatNeedSave?.Invoke(AllPlayerStats);
    }

    private void GameRunsModifierEffectPlayer(List<PlayerStatsType> types, float value)
    {
        foreach(PlayerStatsType type in types)
        {
            foreach(PlayerStat stat in AllPlayerStats)
            {
                if(type == stat.statType)
                {
                    // stat.statValue *= value;
                    stat.activeModifiers.Add(new PlayerStatModifier(StatModifierType.BountyModifiers, type, value, 1, sc.GetCurrentSceneCounter));
                    // OnPlayerStatChange?.Invoke(stat);
                }
            }
        }
        StatsValueCalculator();
        OnPlayerStatNeedSave?.Invoke(AllPlayerStats);
    }

    private void HeadPassiveEffectPlayer(List<PlayerStatsType> types, float value)
    {
        foreach(PlayerStatsType type in types)
        {
            foreach(PlayerStat stat in AllPlayerStats)
            {
                if(type == stat.statType)
                {
                    stat.activeModifiers.Add(new PlayerStatModifier(StatModifierType.HeadsModifiers, type, value, 1, sc.GetCurrentSceneCounter));
                }
            }
        }
        StatsValueCalculator();
        OnPlayerStatNeedSave?.Invoke(AllPlayerStats);
    }

    private void HeadPassiveRevoked()
    {
        foreach(PlayerStat stat in AllPlayerStats)
        {
            List<PlayerStatModifier> currentStatModifiers = new(stat.activeModifiers);
            foreach(PlayerStatModifier statModifier in stat.activeModifiers)
            {
                if(statModifier.modifierType == StatModifierType.HeadsModifiers)
                {
                    currentStatModifiers.Remove(statModifier);
                }
            }
            stat.activeModifiers = currentStatModifiers;
        }
        StatsValueCalculator();
        OnPlayerStatNeedSave?.Invoke(AllPlayerStats);
    }

    private void StatsValueCalculator()
    {
        foreach(PlayerStat stat in AllPlayerStats)
        {
            float newStatValue = stat.statBaseValue;
            if(stat.activeModifiers.Count > 0)
            {
                // first add the additive modifier types
                foreach(PlayerStatModifier modifier in stat.activeModifiers)
                {
                    if(modifier.modifierType == StatModifierType.buffModifiers || modifier.modifierType == StatModifierType.HeadsModifiers)
                    {
                        newStatValue += modifier.modifierValue;
                    }
                }
                // then the multipliers modifier types
                foreach(PlayerStatModifier modifier in stat.activeModifiers)
                {
                    if(modifier.modifierType == StatModifierType.BountyModifiers)
                    {
                        newStatValue *= modifier.modifierValue;
                    }
                }
            }
            if(newStatValue >= stat.statMaxValue)
            {
                stat.statValue = stat.statMaxValue;
            }
            else
            {
                stat.statValue = newStatValue;
            }
            OnPlayerStatChange?.Invoke(stat);
        }
    }
}
