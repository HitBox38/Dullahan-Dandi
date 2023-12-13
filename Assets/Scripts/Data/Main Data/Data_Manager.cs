using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Data_Manager : MonoBehaviour
{
    public Data_Player _playerManager;
    private float timeGameStart = 0;
    private float timeHuntStart = 0;
    private float timeHuntCurrent = 0;
    private int tempRewardCoins = 0;
    private int huntDifficulty = 0;

    public static event Action<Data_Player> SaveLog;
    public static event Action InitializeData;

    private void OnEnable()
    {
        Data_Player.ClearPlayerData += ClearPlayerData;
        Data_Player.AddDataToClear += AddDataToClear;
        SceneController.DataStartHuntTime += DataStartHuntTime;
        SceneController.DataEndHuntTime += DataEndHuntTime;
        SceneController.DataOfDifficulty += DataOfDifficulty;
        PauseMenu.DataOnReset += DataOnReset;
        PlayerCoinsPocket.DataOfCoins += DataOfCoins;
        PlayerCoinsPocket.DataOfHubUpgrades += DataOfHubUpgrades;
        GameRunStatistics.DataOfHuntsWinRate += DataOfHuntsWinRate;
        Reward.DataOfRewards += DataOfRewards;
        RoomRewards.DataOfRoomsCompleted += DataOfRoomsCompleted;
        PlayerDialog.DataOfInteractionsNPC += DataOfInteractionsNPC;
    }

    private void OnDisable()
    {
        Data_Player.ClearPlayerData -= ClearPlayerData;
        Data_Player.AddDataToClear -= AddDataToClear;
        SceneController.DataStartHuntTime -= DataStartHuntTime;
        SceneController.DataEndHuntTime -= DataEndHuntTime;
        SceneController.DataOfDifficulty -= DataOfDifficulty;
        PauseMenu.DataOnReset += DataOnReset;
        PlayerCoinsPocket.DataOfCoins -= DataOfCoins;
        PlayerCoinsPocket.DataOfHubUpgrades -= DataOfHubUpgrades;
        GameRunStatistics.DataOfHuntsWinRate -= DataOfHuntsWinRate;
        Reward.DataOfRewards -= DataOfRewards;
        RoomRewards.DataOfRoomsCompleted -= DataOfRoomsCompleted;
        PlayerDialog.DataOfInteractionsNPC -= DataOfInteractionsNPC;
    }


    private void Awake()
    {
        InitializeData?.Invoke();
        float startTime = Time.time;
        timeGameStart = startTime;
    }
    private void OnApplicationQuit()
    {
        float endTime = Time.time;
        Debug.Log("Manager Quit after:" + _playerManager.TimeGameTotal);
        _playerManager.TimeGameTotal = endTime - timeGameStart;
        timeGameStart = 0;
        SaveLog?.Invoke(_playerManager);
        Debug.Log("Manager Quit after:" + _playerManager.TimeGameTotal);
    }

    private void DataOnReset()
    {
        float endTime = Time.time;
        _playerManager.TimeGameTotal = endTime - timeGameStart;
        timeGameStart = 0;
    }

    private void DataStartHuntTime()
    {
        float huntStart = Time.time;
        timeHuntStart = huntStart;
    }

    private void DataEndHuntTime()
    {
        float endTime = Time.time;
        timeHuntCurrent = endTime - timeHuntStart;
        _playerManager.TimeHuntTotal += timeHuntCurrent;
        _playerManager.HuntsTimeTotal[huntDifficulty] += timeHuntCurrent;
        timeHuntStart = 0;
        timeHuntCurrent = 0;
    }

    private void DataOfCoins(int bountyCoins, int rewardCoins)
    {
        int i = huntDifficulty;
        if (rewardCoins > 0) 
        {
            tempRewardCoins += rewardCoins;
            _playerManager.HuntsCoinsFromRewards[i] += rewardCoins;
        }

        if(bountyCoins > 0)
        {
            _playerManager.HuntsCoinsTotal[i] += (bountyCoins + tempRewardCoins);
            tempRewardCoins = 0;
        }
    }

    private void DataOfHuntsWinRate(bool wonRun)
    {
        int i = huntDifficulty;
        _playerManager.HuntsTried[i] += 1;
        if (wonRun)
        {
            _playerManager.HuntsCompleted[i] += 1;
        }
    }

    private void DataOfRewards(PlayerStatsType rewardType)
    {
        int i = huntDifficulty;
        _playerManager.HuntsBuffsFromRewards[i, (int)rewardType] += 1;
    }

    private void DataOfRoomsCompleted()
    {
        int i = huntDifficulty;
        _playerManager.HuntsRoomsCompleted[i] += 1;
    }

    private void DataOfHubUpgrades()
    {
        _playerManager.HubUpgrades += 1;
    }

    private void DataOfInteractionsNPC(DialogNPC npc)
    {
        if(npc.GetNpcName == "Edern") { _playerManager.HubInteractions[0] += 1; }
        else if(npc.GetNpcName == "Lorcan") { _playerManager.HubInteractions[1] += 1; }
        else if (npc.GetNpcName == "Bert") { _playerManager.HubInteractions[2] += 1; }
        else if(npc.GetNpcName == "Eamon") { _playerManager.HubInteractions[3] += 1; }
    }

    private void DataOfDifficulty(int huntDifficulty)
    {
        this.huntDifficulty = huntDifficulty;
    }

    /// <summary>
    /// Clear Data to initialize at new player encounter
    /// </summary>
    private void AddDataToClear()
    {
        _playerManager.DataToClear.Add(_playerManager.HuntsTried);
        _playerManager.DataToClear.Add(_playerManager.HuntsCompleted);
        _playerManager.DataToClear.Add(_playerManager.HuntsCoinsFromRewards);
        _playerManager.DataToClear.Add(_playerManager.HuntsRoomsCompleted);
        _playerManager.DataToClear.Add(_playerManager.HuntsCoinsTotal);
        _playerManager.DataToClear.Add(_playerManager.HubInteractions);
    }
    private void ClearPlayerData()
    {
        foreach (var a in _playerManager.DataToClear) // Clears the arrays in the list dataToClear
        {
            for (int i = 0; i < a.Length; i++)
            {
                a[i] = 0;
            }
        }

        for (int i = 0; i < _playerManager.HuntsBuffsFromRewards.GetLength(0) * _playerManager.HuntsBuffsFromRewards.GetLength(1); i++)
        {
            _playerManager.HuntsBuffsFromRewards[i % _playerManager.HuntsBuffsFromRewards.GetLength(0), i / _playerManager.HuntsBuffsFromRewards.GetLength(1)] = 0;
        }

        for (int i = 0; i < _playerManager.HuntsTimeTotal.Length; i++)
        {
            _playerManager.HuntsTimeTotal[i] = 0;
        }
    }
}
