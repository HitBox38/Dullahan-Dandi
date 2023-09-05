using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class PlayerCoinsPocket : MonoBehaviour
{
    public static event Action<int> OnPlayerCoinsChange;

    public int PlayerCoinsCounter {get; private set;} = 0;

    private void Awake()
    {
        // TODO add an event to remove coins
        RunsManager.OnPlayerWonRun += CoinsGainFromRun;
        PlayerDataManager.OnGameLoadedNewSceneData += LoadCoinsData;
        PlayerDataManager.OnGameLoadedPlayerData += LoadCoinsData;
        Reward.OnRewardGiveGold += CoinsGainFromRoomRewards;
    }

    private void OnDestroy()
    {
        RunsManager.OnPlayerWonRun -= CoinsGainFromRun;
        PlayerDataManager.OnGameLoadedNewSceneData -= LoadCoinsData;
        PlayerDataManager.OnGameLoadedPlayerData -= LoadCoinsData;
        Reward.OnRewardGiveGold -= CoinsGainFromRoomRewards;
    }

    private void CoinsGainFromRun(BountySO bounty)
    {
        PlayerCoinsCounter += bounty.coinsReward;
        OnPlayerCoinsChange?.Invoke(PlayerCoinsCounter);
    }

    private void CoinsGainFromRoomRewards(int amount)
    {
        PlayerCoinsCounter += amount;
        OnPlayerCoinsChange?.Invoke(PlayerCoinsCounter);
    }

    private void CoinsLose(int loseValue)
    {
        if (PlayerCoinsCounter > 0)
        {
            PlayerCoinsCounter -= loseValue;
            OnPlayerCoinsChange?.Invoke(PlayerCoinsCounter);
        }
    }

    private void LoadCoinsData(PlayerData data)
    {
        PlayerCoinsCounter = data.playerCoins;
        OnPlayerCoinsChange?.Invoke(PlayerCoinsCounter);
    }

}
