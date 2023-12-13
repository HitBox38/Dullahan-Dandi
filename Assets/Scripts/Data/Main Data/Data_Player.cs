using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[Serializable] public class Data_Player
{
    public static event Action AddDataToClear;
    public static event Action ClearPlayerData;
    // General
    private List<int[]> dataToClear = new List<int[]>();
    private int logIndex; // player index, to keep player logs as different logs
    //private Data_Player _playerData;

    // Time
    private float timeGameTotal; // Total time that the player was in game
    private float timeHuntTotal; // Hunt duration

    // Hunts
    private float[] huntsTimeTotal; // Total playtime per difficulty [Tutorial, Novice, Adept, Master]
    private int[] huntsTried; // [Tutorial, Novice, Adept, Master]
    private int[] huntsCompleted; // [Tutorial, Novice, Adept, Master]
    private int[,] huntsBuffsFromRewards; // Buffs as reward per difficulty [Tutorial, Novice, Adept, Master][Power, Nimbleness, Wits, Toughness]
    private int[] huntsCoinsFromRewards; // Coins as reward per difficulty [Tutorial, Novice, Adept, Master]
    private int[] huntsRoomsCompleted; // Total rooms completed per difficulty [Tutorial, Novice, Adept, Master]
    private int[] huntsCoinsTotal; // [chosen coins, not chosen coins] - to identify how much coinage was grated via reward buffs and from simple battle

    // Town/Hub

    private int[] hubInteractions; // Interaction count with NPC's [Edern, Lorcan, Bert, Eamon]
    private int hubUpgrades;

    // Getter Setter
    public int LogIndex { get => logIndex; set => logIndex = value; }
    public float TimeGameTotal { get => timeGameTotal; set => timeGameTotal = value; }
    public float TimeHuntTotal { get => timeHuntTotal; set => timeHuntTotal = value; }
    public float[] HuntsTimeTotal { get => huntsTimeTotal; set => huntsTimeTotal = value; }
    public int[] HuntsTried { get => huntsTried; set => huntsTried = value; }
    public int[] HuntsCompleted { get => huntsCompleted; set => huntsCompleted = value; }
    public int[,] HuntsBuffsFromRewards { get => huntsBuffsFromRewards; set => huntsBuffsFromRewards = value; }
    public int[] HuntsCoinsFromRewards { get => huntsCoinsFromRewards; set => huntsCoinsFromRewards = value; }
    public int[] HuntsRoomsCompleted { get => huntsRoomsCompleted; set => huntsRoomsCompleted = value; }
    public int[] HuntsCoinsTotal { get => huntsCoinsTotal; set => huntsCoinsTotal = value; }
    public int[] HubInteractions { get => hubInteractions; set => hubInteractions = value; }
    public int HubUpgrades { get => hubUpgrades; set => hubUpgrades = value; }
    public List<int[]> DataToClear { get => dataToClear; set => dataToClear = value; }
    //public Data_Player PlayerData { get => _playerData; set => _playerData = value; }


//*******************************************************************
    public Data_Player()
    {
        logIndex = 0;
        timeGameTotal = 0;
        timeHuntTotal = 0;

        huntsTimeTotal = new float[4];
        huntsTried = new int[4];
        huntsCompleted = new int[4];
        huntsCoinsFromRewards = new int[4];
        huntsRoomsCompleted = new int[4];
        huntsCoinsTotal = new int[2];
        huntsBuffsFromRewards = new int[4, 4];

        hubInteractions = new int[4];
        hubUpgrades = 0;

        AddDataToClear?.Invoke();
        ClearPlayerData?.Invoke();
    }

    public Data_Player(float timeGameTotal, float timeHuntTotal, float[] huntsTimeTotal, int[] huntsTried,
        int[] huntsCompleted, int[,] huntsBuffsFromRewards, int[] huntsCoinsFromRewards,
        int[] huntsRoomsCompleted, int[] huntsCoinsTotal, int[] hubInteractions, int hubUpgrades)
    {
        this.timeGameTotal = timeGameTotal;
        this.timeHuntTotal = timeHuntTotal;
        this.huntsTimeTotal = huntsTimeTotal;
        this.huntsTried = huntsTried;
        this.huntsCompleted = huntsCompleted;
        this.huntsBuffsFromRewards = huntsBuffsFromRewards;
        this.huntsCoinsFromRewards = huntsCoinsFromRewards;
        this.huntsRoomsCompleted = huntsRoomsCompleted;
        this.huntsCoinsTotal = huntsCoinsTotal;
        this.hubInteractions = hubInteractions;
        this.hubUpgrades = hubUpgrades;
    } 
}


