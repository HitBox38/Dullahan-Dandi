using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[Serializable] public class PlayerData
{
    /*
    public int score;
    public int lives;
    public string stage;

    public PlayerData()
    {
        lives = 5;
        score = 0;
        stage = "Stage 1";
    }

    public PlayerData(int score, int lives, string stage)
    {
        this.score = score;
        this.lives = lives;
        this.stage = stage;
    }
    */

    // General
    private List<int[]> dataToClear = new List<int[]>();

    // Time
    private float timeGameTotal; // Total time that the player was in game
    private float timeGameStart;
    private float timeHuntTotal; // Hunt duration
    private float timeHuntStart;

    // Hunts
    private float[] huntsTimeTotal; // Total playtime per difficulty [Tutorial, Novice, Adept, Master]
    private int[] huntsTried; // [Tutorial, Novice, Adept, Master]
    private int[] huntsCompleted; // [Tutorial, Novice, Adept, Master]
    private int[,] huntsBuffsFromRewards; // Buffs as reward per difficulty [Tutorial, Novice, Adept, Master][Power, Nimbleness, Wits, Toughness]
    private int[] huntsCoinsFromRewards; // Coins as reward per difficulty [Tutorial, Novice, Adept, Master]
    private int[] huntsRoomsCompleted; // Total rooms copleter per difficulty [Tutorial, Novice, Adept, Master]
    private int[] huntsCoinsTotal; // [chosen coins, not chosen coins] - to identify how much coinage was grated via reward buffs and from simple battle

    // Town/Hub

    private int[] hubInteractions; // Interaction cont with NPC's [Edern, Lorcan, Bert, Eamon]
    private int hubUpgrades;

    public PlayerData()
    {
        timeGameTotal = 0;
        timeHuntTotal = 0;

        huntsTimeTotal = new float[4];
        huntsTried = new int[4];
        huntsCompleted = new int[4];
        huntsCoinsFromRewards = new int[4];
        huntsRoomsCompleted = new int[4];
        huntsCoinsTotal = new int[2];

        huntsBuffsFromRewards = new int[4, 4];

        dataToClear.Add(huntsTried);
        dataToClear.Add(huntsCompleted);
        dataToClear.Add(huntsCoinsFromRewards);
        dataToClear.Add(huntsRoomsCompleted);
        dataToClear.Add(huntsCoinsTotal);

        hubInteractions = new int[4];
        hubUpgrades = 0;


    }

    
    private void Awake()
    {
        float startTime = Time.time;
        timeGameStart = startTime;
    }
    private void OnApplicationQuit()
    {
        float endTime = Time.time;
        timeGameTotal = endTime - timeGameStart;
        timeGameStart = 0;
    }

    private void DataStartHunt()
    {
        float huntStart = Time.time;
        timeHuntStart = huntStart;
    }

    private void DataEndHunt()
    {
        float endTime = Time.time;
        timeHuntTotal = endTime - timeHuntStart;
        timeHuntStart = 0;
    }

    private void ClearPlayerData()
    {
        foreach (var a in dataToClear)
        { 
            for(int i = 0; i < a.Length; i++)
            {
                a[i] = 0;
            }
        }
    }
}


