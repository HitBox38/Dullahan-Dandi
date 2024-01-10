using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Linq;
using UnityEngine.UI;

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
    public float StatValue
    {
        get
        {
            float newStatValue;
            if (MultiplicativeModifier == 0) newStatValue = statBaseValue + AdditiveModifier;
            else newStatValue = (statBaseValue + AdditiveModifier) * MultiplicativeModifier;
            if (newStatValue >= statMaxValue) return statMaxValue;
            if (newStatValue < statMinValue) return statMinValue;
            return newStatValue;
        }
    }
    public float AdditiveModifier = 0;
    public float MultiplicativeModifier = 1;
    public float statBaseValue = 0;
    public float statMaxValue = 0;
    public float statMinValue = 1;
    //public List<StatBuff> activeBuffs;
    public List<PlayerStatModifier> activeModifiers;
}

[System.Serializable]
public class RuntimePlayerStat
{
    public PlayerStat playerStat;
    public Image valueDisplay;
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

    public List<PlayerStat> AllPlayerStats { get; private set; }
    [SerializeField] private List<RuntimePlayerStat> AllRuntimePlayerStats;

    private Dictionary<PlayerStatsType, PlayerStat> AllPlayerStatsDict => AllPlayerStats.ToDictionary(stat => stat.statType, stat => stat);

    [Header("Stats")]
    [SerializeField] private PlayerStat powerStatData;
    [SerializeField] private PlayerStat nimblenessStatData;
    [SerializeField] private PlayerStat witsStatData;
    [SerializeField] private PlayerStat toughnessStatData;

    private SceneController sc;
    private bool didLoadData = false;

    private Coroutine calculateStatsRoutine = null;
    //private HashSet<PlayerStatModifier> appliedModifiers = new();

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
        if (AllPlayerStats == null) return;
        foreach (PlayerStat stat in AllPlayerStats)
        {
            // initialize the stat for other scripts on the player
            OnPlayerStatChange?.Invoke(stat);
            // making sure we see the stat in the inspector
            switch (stat.statType)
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
        if (AllPlayerStats == null) InitializeStatsData();
        else StartCoroutine(CheckForExpiredBuffsOrModifiers());
        yield return new WaitForSeconds(0.1f);
        calculateStatsRoutine ??= StartCoroutine(StatsValueCalculator());
    }

    private void Update()
    {
        if (sc.GetCurrentSceneIndex == sc.GetGameRunsSceneIndex && AllPlayerStats != null)
        {
            foreach (RuntimePlayerStat stat in AllRuntimePlayerStats)
            {
                var matchingStat = AllPlayerStats.FirstOrDefault(ps => ps.statType == stat.playerStat.statType);
                if (matchingStat != null)
                {
                    stat.playerStat = matchingStat;
                }
                stat.valueDisplay.fillAmount = stat.playerStat.StatValue / stat.playerStat.statMaxValue;
            }
        }
    }

    /*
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
                // divide
                foreach(PlayerStatModifier modifier in activeStatModifiers)
                {
                    //appliedModifiers.Remove(modifier);
                    if(modifier.modifierType == StatModifierType.BountyModifiers)
                    {
                        if(modifier.modifierSceneCounter != sc.GetCurrentSceneCounter)
                        {
                            // remove modifier effect
                            // stat.MultiplicativeModifier /= modifier.modifierValue;
                            stat.activeModifiers.Remove(modifier);
                        }
                    }
                    else if (modifier.modifierType == StatModifierType.buffModifiers || modifier.modifierType == StatModifierType.RewardModifers)
                    {
                        if(modifier.modifierSceneCounter + modifier.modifierSceneSurvivingAmount < sc.GetCurrentSceneCounter)
                        {
                            // remove the buff effect
                            // stat.AdditiveModifier -= modifier.modifierValue;
                            stat.activeModifiers.Remove(modifier);
                        }
                    }
                    else
                    {
                        // remove the head effect
                        // stat.AdditiveModifier -= modifier.modifierValue;
                        stat.activeModifiers.Remove(modifier);
                    }
                }
            }
            // OnPlayerStatChange?.Invoke(stat);
        }
        calculateStatsRoutine ??= StartCoroutine(StatsValueCalculator());
        OnPlayerStatNeedSave?.Invoke(AllPlayerStats);
    }
    */

    private IEnumerator CheckForExpiredBuffsOrModifiers()
    {
        while (!didLoadData)
        {
            yield return new WaitForEndOfFrame();
        }

        foreach (PlayerStat stat in AllPlayerStats)
        {
            if (stat.activeModifiers.Count > 0)
            {
                UpdateStatBasedOnModifiers(stat);
            }
            // OnPlayerStatChange?.Invoke(stat); // Uncomment if needed
        }

        calculateStatsRoutine ??= StartCoroutine(StatsValueCalculator());
        OnPlayerStatNeedSave?.Invoke(AllPlayerStats);
    }

    private void UpdateStatBasedOnModifiers(PlayerStat stat)
    {
        List<PlayerStatModifier> modifiersToRemove = new();

        foreach (PlayerStatModifier modifier in stat.activeModifiers)
        {
            if (ShouldRemoveModifier(modifier))
            {
                // Apply or remove the effect as needed
                // ApplyModifierEffect(stat, modifier, false); // Assuming this method adjusts the stat based on the modifier
                modifiersToRemove.Add(modifier);
            }
        }

        foreach (var modifier in modifiersToRemove)
        {
            stat.activeModifiers.Remove(modifier);
        }
    }

    private bool ShouldRemoveModifier(PlayerStatModifier modifier)
    {
        switch (modifier.modifierType)
        {
            case StatModifierType.BountyModifiers:
                return modifier.modifierSceneCounter != sc.GetCurrentSceneCounter;
            case StatModifierType.buffModifiers:
            case StatModifierType.RewardModifers:
                return modifier.modifierSceneCounter + modifier.modifierSceneSurvivingAmount <= sc.GetCurrentSceneCounter;
            default:
                return true;
        }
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
        foreach (PlayerStat stat in AllPlayerStats)
        {
            // initialize the stat for other scripts on the player
            OnPlayerStatChange?.Invoke(stat);
        }
        // OnPlayerStatNeedSave?.Invoke(AllPlayerStats);
        OnPlayerLoadedData?.Invoke();
        didLoadData = true;
    }

    private void PlayerUsedEssence(PlayerStatsType type)
    {
        float value = 0;
        switch (type)
        {
            case PlayerStatsType.Power:
                value = 5;
                break;
            case PlayerStatsType.Nimbleness:
                value = .25f;
                break;
            case PlayerStatsType.Wits:
                value = 5;
                break;
            case PlayerStatsType.Toughness:
                value = 10;
                break;
        }
        var matchingStat = AllPlayerStats.FirstOrDefault(stat => stat.statType == type);
        if (matchingStat != null)
        {
            var modifier = new PlayerStatModifier(StatModifierType.RewardModifers, type, value, 1, sc.GetCurrentSceneCounter);
            matchingStat.activeModifiers.Add(modifier);
        }
        calculateStatsRoutine ??= StartCoroutine(StatsValueCalculator());
        OnPlayerStatNeedSave?.Invoke(AllPlayerStats);
    }

    private void PlayerGotRandomBuff(PlayerStatsType type)
    {
        float value = 0;
        switch (type)
        {
            case PlayerStatsType.Power:
                value = 7;
                break;
            case PlayerStatsType.Nimbleness:
                value = .5f;
                break;
            case PlayerStatsType.Wits:
                value = 10;
                break;
            case PlayerStatsType.Toughness:
                value = 15;
                break;
        }
        var matchingStat = AllPlayerStats.FirstOrDefault(stat => stat.statType == type);
        if (matchingStat != null)
        {
            var modifier = new PlayerStatModifier(StatModifierType.buffModifiers, type, value, 1, sc.GetCurrentSceneCounter);
            matchingStat.activeModifiers.Add(modifier);
        }
        calculateStatsRoutine ??= StartCoroutine(StatsValueCalculator());
        OnPlayerStatNeedSave?.Invoke(AllPlayerStats);
    }

    private void PlayerRecieveBuff(PlayerStatBuffSO buffRecieved)
    {
        // foreach(PlayerStatModifier statBuff in buffRecieved.buffStats)
        // {
        //     foreach(PlayerStat stat in AllPlayerStats)
        //     {
        //         if(stat.statType == statBuff.modifierStatType)
        //         {
        //             // stat.statValue += statBuff.buffAmount;
        //             stat.activeModifiers.Add(statBuff);
        //             // OnPlayerStatChange?.Invoke(stat);
        //         }
        //     }
        // }
        foreach (PlayerStatModifier statBuff in buffRecieved.buffStats)
        {
            if (AllPlayerStatsDict.TryGetValue(statBuff.modifierStatType, out PlayerStat matchingStat))
            {
                matchingStat.activeModifiers.Add(statBuff);
                // OnPlayerStatChange?.Invoke(matchingStat);
            }
        }
        calculateStatsRoutine ??= StartCoroutine(StatsValueCalculator());
        OnPlayerStatNeedSave?.Invoke(AllPlayerStats);
    }

    private void GameRunsModifierEffectPlayer(List<PlayerStatsType> types, float value)
    {
        // foreach(PlayerStat stat in AllPlayerStats)
        // {
        //     foreach(PlayerStatsType type in types)
        //     {
        //         if(type == stat.statType)
        //         {
        //             // stat.statValue *= value;
        //             stat.activeModifiers.Add(new PlayerStatModifier(StatModifierType.BountyModifiers, type, value, 1, sc.GetCurrentSceneCounter));
        //             // OnPlayerStatChange?.Invoke(stat);
        //         }
        //     }
        // }
        foreach (PlayerStatsType type in types)
        {
            if (AllPlayerStatsDict.TryGetValue(type, out PlayerStat matchingStat))
            {
                // stat.statValue *= value;
                matchingStat.activeModifiers.Add(new PlayerStatModifier(StatModifierType.BountyModifiers, type, value, 1, sc.GetCurrentSceneCounter));
                // OnPlayerStatChange?.Invoke(stat);
            }
        }
        calculateStatsRoutine ??= StartCoroutine(StatsValueCalculator());
        OnPlayerStatNeedSave?.Invoke(AllPlayerStats);
    }

    private void HeadPassiveEffectPlayer(List<PlayerStatsType> types, float value)
    {
        // foreach(PlayerStatsType type in types)
        // {
        //     foreach(PlayerStat stat in AllPlayerStats)
        //     {
        //         if(type == stat.statType)
        //         {
        //             stat.activeModifiers.Add(new PlayerStatModifier(StatModifierType.HeadsModifiers, type, value, 1, sc.GetCurrentSceneCounter));
        //         }
        //     }
        // }
        foreach (PlayerStatsType type in types)
        {
            if (AllPlayerStatsDict.TryGetValue(type, out PlayerStat matchingStat))
            {
                // stat.statValue *= value;
                matchingStat.activeModifiers.Add(new PlayerStatModifier(StatModifierType.HeadsModifiers, type, value, 1, sc.GetCurrentSceneCounter));
                // OnPlayerStatChange?.Invoke(stat);
            }
        }
        calculateStatsRoutine ??= StartCoroutine(StatsValueCalculator());
        OnPlayerStatNeedSave?.Invoke(AllPlayerStats);
    }

    private void HeadPassiveRevoked()
    {
        foreach (PlayerStat stat in AllPlayerStats)
        {
            stat.activeModifiers.RemoveAll(modifier => modifier.modifierType == StatModifierType.HeadsModifiers);
        }
        calculateStatsRoutine ??= StartCoroutine(StatsValueCalculator());
        OnPlayerStatNeedSave?.Invoke(AllPlayerStats);
    }

    private IEnumerator StatsValueCalculator()
    {
        foreach (PlayerStat stat in AllPlayerStats)
        {
            stat.AdditiveModifier = 0;
            stat.MultiplicativeModifier = 1;
            if (stat.activeModifiers.Count > 0)
            {
                foreach (PlayerStatModifier modifier in stat.activeModifiers)
                {
                    if (modifier.modifierStatType == stat.statType)
                    {
                        switch (modifier.modifierType)
                        {
                            case StatModifierType.buffModifiers:
                            case StatModifierType.HeadsModifiers:
                            case StatModifierType.RewardModifers:
                                stat.AdditiveModifier += modifier.modifierValue;
                                break;

                            case StatModifierType.BountyModifiers:
                                stat.MultiplicativeModifier *= modifier.modifierValue;
                                break;
                        }
                    }
                }
                switch (stat.statType)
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
                yield return new WaitForEndOfFrame();
                OnPlayerStatChange?.Invoke(stat);
            }
        }
        yield return new WaitForEndOfFrame();
        calculateStatsRoutine = null;
    }
}
