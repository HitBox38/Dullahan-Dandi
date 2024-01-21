using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Linq;
using DG.Tweening;

[Serializable]
public class SerializableBossesLibrary
{
  public List<int> bountySuccessRequired = new();
  public List<Enemy> bossToSpawn = new();
}

public class RunsManager : MonoBehaviour
{
    public static event Action<List<PlayerStatsType>, float> OnModifierForPlayer;
    public static event Action<List<EnemyStatType>, float> OnModifierForEnemy;
    public static event Action<List<HeadAbilityModifier>> OnModifierForHead;
    public static event Action<float> OnModifierForRoom;
    public static event Action<float> OnModifierForRoomGenerator;
    public static event Action<List<EnemyWaveLevel>, int> OnWaveLevelForRoom;

    public static event Action<BountySO, bool> OnPlayerWonRun;
    public static event Action<BountySO, bool> OnPlayerLostRun;
    public static event Action OnRunStart;
    public static event Action OnCallGeneration;
    public static event Action<Enemy> OnUpdateBoss;

    private SceneController sc;
    private BountySO _currentBounty = null;
    private bool didPlayerLoadData = false;
    private BspDungeonCreator runGenerator;
    private List<Room> roomsLeftForPlayer = null;

    private int currentBossIndex = 0;
    [SerializeField] private SerializableBossesLibrary bossesAndTheirBountyIndex;

    // public PlayerStatistics Statistics {get; private set;} = null;
    public bool IsPlayerInRun {get; private set;} = false;
    public Head EquippedHead {get; private set;} = null;
    public List<Room> GetRoomsLeftForPlayer => roomsLeftForPlayer;

    // Start is called before the first frame update
    private void Awake()
    {
        sc = GetComponent<SceneController>();
        // runGenerator = GetComponent<RunGenerator>();
        runGenerator = GetComponent<BspDungeonCreator>();
    }

    private void OnEnable()
    {
        SceneController.OnSceneMove += SceneMoved;
        PlayerStatsManager.OnPlayerLoadedData += PlayerLoadedData;
        HeadStorage.OnHeadEquippedChange += HeadEquipChange;
        RoomRewards.OnRoomRewardTaken += PlayerFinishedRoom;
        Room.OnPlayerDeafetBossRoom += PlayerFinishedRoom;
        runGenerator.OnRoomGenerated += AddRoomsList;
        runGenerator.OnBspGenerationDone += StartAfterDungeonGeneration;
        // runGenerator.OnBranchRoomAfterRemove += RemoveRoomsList;
        PlayerHealthManager.OnPlayerDied += PlayerDied;
        PlayerDataManager.OnGameLoadedNewSceneData += GetWonRuns;
        PauseMenu.OnGameGiveUp += PlayerDied;
        
    }

    private void OnDisable()
    {
        SceneController.OnSceneMove -= SceneMoved;
        PlayerStatsManager.OnPlayerLoadedData -= PlayerLoadedData;
        HeadStorage.OnHeadEquippedChange -= HeadEquipChange;
        RoomRewards.OnRoomRewardTaken -= PlayerFinishedRoom;
        Room.OnPlayerDeafetBossRoom -= PlayerFinishedRoom;
        runGenerator.OnRoomGenerated -= AddRoomsList;
        runGenerator.OnBspGenerationDone -= StartAfterDungeonGeneration;
        // runGenerator.OnBranchRoomAfterRemove -= RemoveRoomsList;
        PlayerHealthManager.OnPlayerDied -= PlayerDied;
        PlayerDataManager.OnGameLoadedNewSceneData -= GetWonRuns;
        PauseMenu.OnGameGiveUp -= PlayerDied;
    }
    private void AddRoomsList(Room room)
    {
        roomsLeftForPlayer ??= new();
        roomsLeftForPlayer.Add(room);
        OnUpdateBoss?.Invoke(bossesAndTheirBountyIndex.bossToSpawn[currentBossIndex]);
    }

    // private void RemoveRoomsList(Room room)
    // {
    //     if(roomsLeftForPlayer.Count > 0) roomsLeftForPlayer.Remove(room);
    // }

    private void GetWonRuns(PlayerData data)
    {
        if(data.bountiesCompleted == 0 && data.bountiesFailed == 0)
        {
            // first run TODO: make run easy
        }
        else if(data.bountiesCompleted >= 1)
        {
            int bossIndex = 0;
            for(int i = 0; i < bossesAndTheirBountyIndex.bountySuccessRequired.Count; i++)
            {
                // if(bossesAndTheirBountyIndex.bountySuccessRequired[i] > data.bountiesCompleted) break;
                // bossIndex = i;
                Debug.Log($"{bossesAndTheirBountyIndex.bountySuccessRequired[i]} || {data.bountiesCompleted}");
                if(bossesAndTheirBountyIndex.bountySuccessRequired[i] <= data.bountiesCompleted)
                {
                    bossIndex = i; // Update bossIndex if condition is met
                }
            }
            // goto RunGenerator
            currentBossIndex = bossIndex;
        }
    }

    private void PlayerFinishedRoom(Room room)
    {
        if(room.GetIsBossRoom) 
        {
            OnPlayerWonRun?.Invoke(_currentBounty, true);
            IsPlayerInRun = false;
        }
        roomsLeftForPlayer.Remove(room);
        // room.OnPlayerFinishedRoom -= PlayerFinishedRoom;
        if(roomsLeftForPlayer.Count <= 0) return;

        // TODO: move doors down
        foreach(Corridor corridor in room.GetRoomCorridors)
        {
            foreach(DungeonDoor door in corridor.Doors)
            {
                if(door.ConnectedRoom == room) door.doorObject.transform.DOMoveY(-5f, 1);
            }
        }
        // if(room.roomType == RoomType.Branching)
        // {
        //     roomsLeftForPlayer[0].entrance.DOMoveY(-25, 1);
        //     roomsLeftForPlayer[1].entrance.DOMoveY(-25, 1);
        // }
        // else
        // {
        //     roomsLeftForPlayer[0].entrance.DOMoveY(-25, 1);
        // }
    }

    private void Update()
    {
        if(IsPlayerInRun)
        {
            if(roomsLeftForPlayer.Count <= 0)
            {
                OnPlayerWonRun?.Invoke(_currentBounty, true);
                IsPlayerInRun = false;
            }
        }
    }

    private void PlayerLoadedData()
    {
        didPlayerLoadData = true;
    }

    private void SceneMoved(int index)
    {
        didPlayerLoadData = false;
        roomsLeftForPlayer = new();
        if(index == sc.GetGameRunsSceneIndex && !IsPlayerInRun)
        {
            StartCoroutine(StartMods());
            // Statistics = new();
        }
        else
        {
            IsPlayerInRun = false;
            // Statistics = null;
        }
    }

    private IEnumerator StartMods()
    {
        while(!didPlayerLoadData) // making the function wait until the player loaded the data
        {
            yield return new WaitForEndOfFrame(); 
        }
        yield return new WaitForSeconds(PlayerDataManager.Instance.GetRecieverLoadDelay);
        _currentBounty = sc.GetCurrentBounty;
        if(_currentBounty.allBountyModifiers.Count > 0) 
        {
            foreach(BountyModifierSO modifier in _currentBounty.allBountyModifiers)
            {
                if(modifier.modifierEffects.playerModifierStatTypes.Count != 0)
                    OnModifierForPlayer?.Invoke(modifier.modifierEffects.playerModifierStatTypes, modifier.modifierVariable);
                if(modifier.modifierEffects.enemyModifierStatTypes.Count != 0)
                    OnModifierForEnemy?.Invoke(modifier.modifierEffects.enemyModifierStatTypes, modifier.modifierVariable);
                if(modifier.modifierEffects.headAbilityModifiers.Count != 0)
                    OnModifierForHead?.Invoke(modifier.modifierEffects.headAbilityModifiers);
                if(modifier.modifierEffects.enemiesSpawnerModifier && modifier.modifierVariable != 0)
                    OnModifierForRoom?.Invoke(modifier.modifierVariable);
                if(modifier.modifierEffects.runsLengthModifier && modifier.modifierVariable != 0)
                    OnModifierForRoomGenerator?.Invoke(modifier.modifierVariable * _currentBounty.huntLength);
            }
        }
        OnCallGeneration?.Invoke();
    }

    private void StartAfterDungeonGeneration()
    {
        StartCoroutine(StartDungeonCoroutine());
    }

    private IEnumerator StartDungeonCoroutine()
    {
        while(!didPlayerLoadData) // making the function wait until the player loaded the data
        {
            yield return new WaitForEndOfFrame(); 
        }
        yield return new WaitForSeconds(PlayerDataManager.Instance.GetRecieverLoadDelay);
        OnRunStart?.Invoke();
        IsPlayerInRun = true;
        // order the room list
        roomsLeftForPlayer = roomsLeftForPlayer.OrderByDescending(child => child.GetSetRoomNode.TreeLayerIndex).ToList();
        OnWaveLevelForRoom?.Invoke(_currentBounty.levels, roomsLeftForPlayer.Count);
        FindObjectOfType<PlayerMovement>().transform.position = roomsLeftForPlayer[0].transform.position + Vector3.up * 1.5f;
    }

    private void HeadEquipChange(Head head)
    {
        if(head != EquippedHead && head.gameObject != null)
        {
            GameObject temp = Instantiate(head.gameObject, transform);
            EquippedHead = temp.GetComponent<Head>();
            temp.SetActive(false);
        } 
    }

    private void PlayerDied()
    {
        OnPlayerLostRun?.Invoke(_currentBounty, false);
    }
}
