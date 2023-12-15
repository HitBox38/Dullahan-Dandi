using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Data_Manager : MonoBehaviour
{
    public Data_Player _playerManager;
    private List<int[]> dataToClear = new List<int[]>();
    private float timeGameStart = 0;
    private float timeHuntStart = 0;
    private float timeHuntCurrent = 0;
    private int tempRewardCoins = 0;
    public int huntDifficulty = 0;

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
        DialogNPC.DataOfInteractionsNPC += DataOfInteractionsNPC;
        Data_Log_Manager.DataLogIndex += DataLogIndex;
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
        DialogNPC.DataOfInteractionsNPC -= DataOfInteractionsNPC;
        Data_Log_Manager.DataLogIndex += DataLogIndex;
    }

    public List<int[]> DataToClear { get => dataToClear; set => dataToClear = value; }

    private void Awake()
    {
        float startTime = Time.time;
        timeGameStart = startTime;
    }
    private void Start()
    {
        InitializeData?.Invoke();
    }
    private void OnApplicationQuit()
    {
        float endTime = Time.time;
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
        SaveLog?.Invoke(_playerManager);
        Debug.Log("Manager Quit after:" + _playerManager.TimeGameTotal);
    }

    private void DataStartHuntTime()
    {
        float huntStart = Time.time;
        timeHuntStart = huntStart;
        Debug.Log("START HUNT");
    }

    private void DataEndHuntTime()
    {
        float endTime = Time.time;
        timeHuntCurrent = endTime - timeHuntStart;
        _playerManager.TimeHuntTotal += timeHuntCurrent;
        _playerManager.HuntsTimeTotal[huntDifficulty] += timeHuntCurrent;
        SaveLog?.Invoke(_playerManager);
        timeHuntStart = 0;
        timeHuntCurrent = 0;
        Debug.Log($"END HUNT {huntDifficulty} :" + _playerManager.HuntsTimeTotal[huntDifficulty]);
    }

    private void DataOfCoins(int bountyCoins, int rewardCoins)
    {
        if (rewardCoins > 0) 
        {
            tempRewardCoins += rewardCoins;
            _playerManager.HuntsCoinsFromRewards[0] += rewardCoins;
        }

        if(bountyCoins > 0)
        {
            _playerManager.HuntsCoinsTotal[1] += (bountyCoins + tempRewardCoins);
            tempRewardCoins = 0;
        }

        SaveLog?.Invoke(_playerManager);
    }

    private void DataOfHuntsWinRate(bool wonRun)
    {
        int i = huntDifficulty;
        _playerManager.HuntsTried[i] += 1;
        if (wonRun)
        {
            _playerManager.HuntsCompleted[i] += 1;
        }

        SaveLog?.Invoke(_playerManager);
    }

    private void DataOfRewards(PlayerStatsType rewardType)
    {
        int i = huntDifficulty;
        _playerManager.HuntsBuffsFromRewards[i, (int)rewardType] += 1;

        SaveLog?.Invoke(_playerManager);
    }

    private void DataOfRoomsCompleted()
    {
        int i = huntDifficulty;
        _playerManager.HuntsRoomsCompleted[i] += 1;
        Debug.Log("ROOM PASSED");

        SaveLog?.Invoke(_playerManager);
    }

    private void DataOfHubUpgrades()
    {
        _playerManager.HubUpgrades += 1;

        SaveLog?.Invoke(_playerManager);
    }

    private void DataOfInteractionsNPC(string name)
    {
        Debug.Log("NPC TALKED TO");
        if (name == "Edern") { _playerManager.HubInteractions[0] += 1; Debug.Log("Edern" + _playerManager.HubInteractions[0]); }
        else if(name == "Lorcan") { _playerManager.HubInteractions[1] += 1; Debug.Log("Lorcan" + _playerManager.HubInteractions[1]); }
        else if (name == "Burt") { _playerManager.HubInteractions[2] += 1; Debug.Log("Bert" + _playerManager.HubInteractions[2]); }
        else if(name == "Eamon") { _playerManager.HubInteractions[3] += 1; Debug.Log("Eamon" + _playerManager.HubInteractions[3]); }

        SaveLog?.Invoke(_playerManager);
    }

    private void DataOfDifficulty(int huntDifficulty)
    {
        this.huntDifficulty = huntDifficulty;
    }

    private void DataLogIndex(int index)
    {
        _playerManager.LogIndex = index;
    }

    /// <summary>
    /// Clear Data to initialize at new player encounter
    /// </summary>
    private void AddDataToClear()
    {
        DataToClear.Add(_playerManager.HuntsTried);
        DataToClear.Add(_playerManager.HuntsCompleted);
        DataToClear.Add(_playerManager.HuntsCoinsFromRewards);
        DataToClear.Add(_playerManager.HuntsRoomsCompleted);
        DataToClear.Add(_playerManager.HuntsCoinsTotal);
        DataToClear.Add(_playerManager.HubInteractions);
    }
    private void ClearPlayerData()
    {
        foreach (var a in DataToClear) // Clears the arrays in the list dataToClear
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
