using UnityEngine;
using System;

public class PlayerCoinsPocket : MonoBehaviour
{
    public static event Action<int> OnPlayerCoinsChange;
    private Data_Manager _dataManager; // Kirill's Data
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

    private void CoinsGainFromRun(BountySO bounty, bool _)
    {
        _dataManager.DataOfCoins(bounty.coinsReward, 0); // Kirill's Data, need difficulty
        //_dataManager.DataOfCoins(bounty.coinsReward, 0, difficulty); // Kirill's Data
        PlayerCoinsCounter += bounty.coinsReward;
        OnPlayerCoinsChange?.Invoke(PlayerCoinsCounter);
    }

    private void CoinsGainFromRoomRewards(int amount)
    {
        _dataManager.DataOfCoins(0,amount); // Kirill's Data, need difficulty
        //_dataManager.DataOfCoins(0, amount, difficulty); // Kirill's Data
        PlayerCoinsCounter += amount;
        OnPlayerCoinsChange?.Invoke(PlayerCoinsCounter);
    }

    private void CoinsLose(int loseValue)
    {
        if (PlayerCoinsCounter > 0)
        {
            PlayerCoinsCounter -= loseValue;
            _dataManager.DataOfHubUpgrades(); // KIrill's Data
            OnPlayerCoinsChange?.Invoke(PlayerCoinsCounter);
        }
    }

    private void LoadCoinsData(PlayerData data)
    {
        PlayerCoinsCounter = data.playerCoins;
        OnPlayerCoinsChange?.Invoke(PlayerCoinsCounter);
    }

}
