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
        // TODO add an event to add or remove coins
        RunsManager.OnPlayerWonRun += CoinsGain;
        PlayerDataManager.OnGameLoadedNewScene += LoadCoinsData;
        PlayerDataManager.OnGameLoadedPlayerData += LoadCoinsData;
    }

    private void OnDestroy()
    {
        RunsManager.OnPlayerWonRun -= CoinsGain;
        PlayerDataManager.OnGameLoadedNewScene -= LoadCoinsData;
        PlayerDataManager.OnGameLoadedPlayerData -= LoadCoinsData;
    }

    private void CoinsGain(int gainValue)
    {
        PlayerCoinsCounter += gainValue;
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
