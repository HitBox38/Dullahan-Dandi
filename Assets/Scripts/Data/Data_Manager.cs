using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Data_Manager : MonoBehaviour
{
    private DataFromPlayer _data;
    private void Awake()
    {
        float startTime = Time.time;
        _data.TimeGameStart = startTime;
    }
    private void OnApplicationQuit()
    {
        float endTime = Time.time;
        _data.TimeGameTotal = endTime - _data.TimeGameStart;
        _data.TimeGameStart = 0;
    }

    public void DataStartHuntTime()
    {
        float huntStart = Time.time;
        _data.TimeHuntStart = huntStart;
    }

    public void DataEndHuntTime()
    {
        float endTime = Time.time;
        _data.TimeHuntTotal = endTime - _data.TimeHuntStart;
        _data.TimeHuntStart = 0;
    }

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
