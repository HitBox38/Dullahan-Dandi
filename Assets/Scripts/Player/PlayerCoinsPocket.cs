using UnityEngine;
using System;

public class PlayerCoinsPocket : MonoBehaviour
{
    public static event Action<int> OnPlayerCoinsChange;
    public static event Action<int, int> DataOfCoins; // Kirill's Data
    public static event Action DataOfHubUpgrades;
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
        DataOfCoins?.Invoke(bounty.coinsReward,0); // Kirill's Data
        PlayerCoinsCounter += bounty.coinsReward;
        OnPlayerCoinsChange?.Invoke(PlayerCoinsCounter);
    }

    private void CoinsGainFromRoomRewards(int amount)
    {
        DataOfCoins?.Invoke(0, amount); // Kirill's Data
        PlayerCoinsCounter += amount;
        OnPlayerCoinsChange?.Invoke(PlayerCoinsCounter);
    }

    private void CoinsLose(int loseValue)
    {
        if (PlayerCoinsCounter > 0)
        {
            PlayerCoinsCounter -= loseValue;
            DataOfHubUpgrades?.Invoke(); // KIrill's Data
            OnPlayerCoinsChange?.Invoke(PlayerCoinsCounter);
        }
    }

    private void LoadCoinsData(PlayerData data)
    {
        PlayerCoinsCounter = data.playerCoins;
        OnPlayerCoinsChange?.Invoke(PlayerCoinsCounter);
    }

}
