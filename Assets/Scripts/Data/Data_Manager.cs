using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Android.Types;
using Unity.Burst.CompilerServices;
using UnityEditorInternal;
using UnityEngine;

public class Data_Manager : MonoBehaviour
{
    

    private DataFromPlayer _data;

    private float timeGameStart = 0;
    private float timeHuntStart = 0;
    private float timeHuntCurrent = 0;
    private int tempRewardCoins = 0;
    private int huntDifficulty = 0;

    private void OnEnable()
    {
        SceneController.DataStartHuntTime += DataStartHuntTime;
        SceneController.DataStartHuntTime_ += DataStartHuntTime;
    }

    private void OnDisable()
    {
        SceneController.DataStartHuntTime -= DataStartHuntTime;
        SceneController.DataStartHuntTime_ -= DataStartHuntTime;
    }


    private void Awake()
    {
        float startTime = Time.time;
        timeGameStart = startTime;
    }
    private void OnApplicationQuit()
    {
        float endTime = Time.time;
        _data.TimeGameTotal = endTime - timeGameStart;
        timeGameStart = 0;
    }

    public void DataOnReset()
    {
        float endTime = Time.time;
        _data.TimeGameTotal = endTime - timeGameStart;
        timeGameStart = 0;
    }

    private void DataStartHuntTime()
    {
        this.huntDifficulty = 0;
        float huntStart = Time.time;
        timeHuntStart = huntStart;
    }

    private void DataStartHuntTime(int huntDifficulty)
    {
        this.huntDifficulty = huntDifficulty;
        float huntStart = Time.time;
        timeHuntStart = huntStart;
    }


    public void DataEndHuntTime()
    {
        float endTime = Time.time;
        timeHuntCurrent = endTime - timeHuntStart;
        _data.TimeHuntTotal += timeHuntCurrent;
        _data.HuntsTimeTotal[huntDifficulty] += timeHuntCurrent;
        timeHuntStart = 0;
        timeHuntCurrent = 0;
    }

    public void DataOfCoins(int bountyCoins, int rewardCoins, int huntDifficulty)
    {
        int i = huntDifficulty;
        if (rewardCoins > 0) 
        {
            tempRewardCoins += rewardCoins;
            _data.HuntsCoinsFromRewards[i] += rewardCoins;
        }

        if(bountyCoins > 0)
        {
            _data.HuntsCoinsTotal[i] += (bountyCoins + tempRewardCoins);
            tempRewardCoins = 0;
        }
    }

    public void DataOfCoins(int bountyCoins, int rewardCoins)
    {
        int i = 0;
        if (rewardCoins > 0)
        {
            tempRewardCoins += rewardCoins;
            _data.HuntsCoinsFromRewards[i] += rewardCoins;
        }

        if (bountyCoins > 0)
        {
            _data.HuntsCoinsTotal[i] += (bountyCoins + tempRewardCoins);
            tempRewardCoins = 0;
        }
    }

    public void DataOfHuntsWinRate(bool wonRun, int huntDifficulty)
    {
        int i = huntDifficulty;
        _data.HuntsTried[i] += 1;
        if (wonRun)
        {
            _data.HuntsCompleted[i] += 1;
        }
    }

    public void DataOfHuntsWinRate(bool wonRun)
    {
        int i = 0;
        _data.HuntsTried[i] += 1;
        if (wonRun)
        {
            _data.HuntsCompleted[i] += 1;
        }
    }

    public void  DataOfRewards(PlayerStatsType rewardType, int huntDifficulty)
    {
        int i = huntDifficulty;
        _data.HuntsBuffsFromRewards[i, (int)rewardType] += 1;
    }
    public void DataOfRewards(PlayerStatsType rewardType)
    {
        int i = 0;
        _data.HuntsBuffsFromRewards[i, (int)rewardType] += 1;
    }

    public void DataOfRoomsCompleted()
    {
        int i = 0;
        _data.HuntsRoomsCompleted[i] += 1;
    }

    public void DataOfRoomsCompleted(int huntDifficulty)
    {
        int i = huntDifficulty;
        _data.HuntsRoomsCompleted[i] += 1;
    }

    public void DataOfHubUpgrades()
    {
        _data.HubUpgrades += 1;
    }

    public void DataOfInteractionsNPC(DialogNPC npc)
    {
        if(npc.GetNpcName == "Edern") { _data.HubInteractions[0] += 1; }
        else if(npc.GetNpcName == "Lorcan") { _data.HubInteractions[1] += 1; }
        else if (npc.GetNpcName == "Bert") { _data.HubInteractions[2] += 1; }
        else if(npc.GetNpcName == "Eamon") { _data.HubInteractions[3] += 1; }
    }

    /// <summary>
    /// Clear Data to initialize at new player encounter
    /// </summary>
    public void AddDataToClear()
    {
        _data.DataToClear.Add(_data.HuntsTried);
        _data.DataToClear.Add(_data.HuntsCompleted);
        _data.DataToClear.Add(_data.HuntsCoinsFromRewards);
        _data.DataToClear.Add(_data.HuntsRoomsCompleted);
        _data.DataToClear.Add(_data.HuntsCoinsTotal);
        _data.DataToClear.Add(_data.HubInteractions);
    }
    public void ClearPlayerData()
    {
        foreach (var a in _data.DataToClear) // Clears the arrays in the list dataToClear
        {
            for (int i = 0; i < a.Length; i++)
            {
                a[i] = 0;
            }
        }

        for (int i = 0; i < _data.HuntsBuffsFromRewards.GetLength(0) * _data.HuntsBuffsFromRewards.GetLength(1); i++)
        {
            _data.HuntsBuffsFromRewards[i % _data.HuntsBuffsFromRewards.GetLength(0), i / _data.HuntsBuffsFromRewards.GetLength(1)] = 0;
        }

        for (int i = 0; i < _data.HuntsTimeTotal.Length; i++)
        {
            _data.HuntsTimeTotal[i] = 0;
        }
    }
}
