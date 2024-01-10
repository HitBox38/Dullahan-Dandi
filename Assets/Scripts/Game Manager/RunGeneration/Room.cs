using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using System;
using Unity.AI.Navigation;

// public enum RoomType
// {
//     CornerTurnLeft,
//     CornerTurnRight,
//     LongRoom,
//     NormalRoom,
//     Branching,
// }

public class Room : MonoBehaviour
{
    public BspNode GetSetRoomNode { get => roomNode; set => roomNode = value; }

    public static event Action<List<EnemyStatType>, float, Enemy> OnModifierForEnemy;
    public static event Action<Room> OnPlayerEnterRoom;
    public static event Action<Transform, BoxCollider> OnPlayerEnterBossRoom;
    public static event Action<Room> OnPlayerDeafetBossRoom;
    public static event Action OnPlayerRoomComplete;
    public static event Action OnRoomSpawnEnemy;

    public event Action<Room> OnPlayerFinishedRoom;

    public bool Visited { get; private set; } = false;

    public bool isFirstRoom;

    public bool GetIsBossRoom => isBossRoom;
    public int GetRoomIndex => roomIndex;

    [SerializeField] private GameObject bossToSpawn;
    //[SerializeField, Min(1)] private float enemiesToSpawnMultiplierBase;
    //[SerializeField] private int maxEnemiesToSpawn;
    [SerializeField] private BoxCollider spawnAreaCollider;
    // [SerializeField] private bool isBranchingRoom = false;
    [SerializeField] private LayerMask wallsLayers;

    [SerializeField] private GameObject enemySpawnIdicatorPrefab;

    private bool isBossRoom = false;
    private Enemy bossEnemy;
    private bool didPlayerEnter = false;
    private bool didRoomStart = false;
    private bool didRoomEnded = false;
    private bool didSpawnEnemies = false;
    private List<EnemyWave> roomWaves;
    private float timeBetweenWaves;
    private List<Enemy> enemiesSpawned = new();
    private BoxCollider col;
    private List<EnemyStatType> enemyStatModifiers = new();
    private float enemyModifierValue = new();
    private int roomIndex = 0;
    private NavMeshSurface groundSurface;
    private float enemiesToSpawnMultiplier = 1;

    private BspNode roomNode;

    private List<Corridor> roomCorridors = new();
    public List<Corridor> GetRoomCorridors => roomCorridors;
    
    // private RunsManager runManager;

    private void OnEnable()
    {
        col = GetComponent<BoxCollider>();
        // runManager = FindObjectOfType<RunsManager>();
        StartCoroutine(EnableCoroutine());
    }

    private IEnumerator EnableCoroutine()
    {
        while(roomNode == null)
        {
            yield return null;
        }
        // start the room calculation
        CalculateRoom();
        // get modifiers and boss if necessary
        RunsManager.OnModifierForEnemy += EnemyModifiersGetter;
        RunsManager.OnModifierForRoom += SetEnemiesCountMultiplier;
        RunsManager.OnWaveLevelForRoom += SetLevelsWaves;
        // List<Room> roomsLeftForPlayer = runManager.GetRoomsLeftForPlayer;
        // for(int i = 0; i < roomsLeftForPlayer.Count; i++)
        // {
        //     if(roomsLeftForPlayer[i] == this) roomIndex = i;
        // }
    }

    private void OnDisable()
    {
        RunsManager.OnModifierForEnemy -= EnemyModifiersGetter;
        RunsManager.OnModifierForRoom -= SetEnemiesCountMultiplier;
        RunsManager.OnWaveLevelForRoom -= SetLevelsWaves;
    }

    public void SetIsBossRoom(Enemy boss)
    {
        isBossRoom = true;
        bossToSpawn = boss.gameObject;
    }
    
    public void SetRoomIndex(int index)
    {
        roomIndex = index;
    }

    private void SetLevelsWaves(List<EnemyWaveLevel> waveList, int roomCount)
    {
        // Debug.Log($"roomIndex: {roomIndex}, roomSizeMagnitude: {col.size.magnitude}");
        // Normalize the room index and room size
        float normalizedIndex = (float)roomIndex / roomCount;
        float normalizedSize = col.size.normalized.magnitude;
        // Calculate a base level using normalized values
        float baseLevel = normalizedIndex * normalizedSize * roomCount;
        float roomLevel = Mathf.Clamp(baseLevel, 0, roomCount);
        // Debug.Log(roomLevel.ToString());
        List<EnemyWaveLevel> newWaveList = waveList.FindAll(s => roomLevel >= s.minAcceptableRoomLevel && roomLevel <= s.maxAcceptableRoomLevel);
        if(newWaveList.Count <= 0)
        {
            EnemyWaveLevel firstWaveLevel = waveList[0];
            roomWaves = firstWaveLevel.waves;
            timeBetweenWaves = firstWaveLevel.timeBetweenWaves;
            return;
        }
        EnemyWaveLevel waveLevel = newWaveList[UnityEngine.Random.Range(0, newWaveList.Count)];
        roomWaves = waveLevel.waves;
        timeBetweenWaves = waveLevel.timeBetweenWaves;
    }

    private void CalculateRoom()
    {
        Vector2 centerOfRoom = roomNode.ToRectInt().center;
        Vector2 sizeOfRoom = roomNode.ToRectInt().size;
        col.size = new(sizeOfRoom.x, 10, sizeOfRoom.y);
        spawnAreaCollider.size  = new(col.size.x - 2f, 8.5f, col.size.z - 2f);
        groundSurface = GetComponentInChildren<NavMeshSurface>();
        groundSurface.size = new(col.size.x, 10, col.size.z);
        groundSurface.center = new(centerOfRoom.x, 0, centerOfRoom.y);
    }
    private void EnemyModifiersGetter(List<EnemyStatType> statModifiers, float modifierValue)
    {
        enemyStatModifiers = statModifiers;
        enemyModifierValue = modifierValue;
    }

    private void SetEnemiesCountMultiplier(float multiplier)
    {
        enemiesToSpawnMultiplier = multiplier;
    }

    public void AddConnectedCorridor(Corridor corr)
    {
        roomCorridors.Add(corr);
    }

    private IEnumerator Start()
    {
        while(roomNode == null)
        {
            yield return null;
        }

        yield return new WaitForSeconds(PlayerDataManager.Instance.GetRecieverLoadDelay);
        // if(isBossRoom)
        // {
        //     bossEnemy.OnEnemyDeath += BossDead;
        //     // bossEnemy.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        //     // bossEnemy.SetPositionAndRotation(transform.position + Vector3.up * 1.5f, Quaternion.LookRotation(enterPoint.position - transform.position));
        //     // bossEnemy.SetParent(null);
        // }
        // else 
        if(isFirstRoom)
        {
            didPlayerEnter = true;
            Visited = true;
            StartCoroutine(SpawnEnemies());
            groundSurface.BuildNavMesh();
        }
    }

    private void Update()
    {
        if (didPlayerEnter && !isBossRoom && didRoomStart && didSpawnEnemies)
        {
            if(enemiesSpawned.Count <= 0)
            {
                // finished room
                if(!didRoomEnded)
                {
                    OnPlayerFinishedRoom?.Invoke(this);
                    OnPlayerRoomComplete?.Invoke();
                    didRoomEnded = true;
                }
            }
        }
        else if(isBossRoom && didPlayerEnter && !didRoomStart)
        {
            // start boss battle
            didRoomStart = true;
        }
    }

    private void BossDead(Enemy _)
    {
        if(isBossRoom && didPlayerEnter && didRoomStart)
        {
            OnPlayerFinishedRoom?.Invoke(this);
            OnPlayerRoomComplete?.Invoke();
            OnPlayerDeafetBossRoom?.Invoke(this);
            bossEnemy.OnEnemyDeath -= BossDead;
        }
    }

    private void EnemyDead(Enemy enemy)
    {
        if(didPlayerEnter && !isBossRoom)
        {
            enemiesSpawned.Remove(enemy);
            enemy.OnEnemyDeath -= EnemyDead;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(!didPlayerEnter && other.CompareTag("Player") && !Visited)
        {
            StartCoroutine(MoveDoorsUp());
            StartCoroutine(BuildNavMeshDelayed());
            didPlayerEnter = true;
            Visited = true;
            OnPlayerEnterRoom?.Invoke(this);
            if(!isBossRoom && !isFirstRoom)
            {
                StartCoroutine(SpawnEnemies());
            }
            else if(isBossRoom)
            {
                StartCoroutine(SpawnBoss(other.transform));
            }
        }
    }

    private IEnumerator MoveDoorsUp()
    {
        yield return new WaitForSeconds(1f);
        foreach(Corridor corridor in GetRoomCorridors)
        {
            foreach(DungeonDoor door in corridor.Doors)
            {
                if(door.ConnectedRoom == this) door.doorObject.transform.DOMoveY(0f, .75f);
            }
        }
    }

    private IEnumerator SpawnBoss(Transform transform)
    {
        Vector2 roomCenter = roomNode.ToRectInt().center;
        bossEnemy = Instantiate(bossToSpawn, new(roomCenter.x, 2, roomCenter.y), Quaternion.identity).GetComponent<Enemy>();
        yield return new WaitForSeconds(PlayerDataManager.Instance.GetRecieverLoadDelay);
        bossEnemy.OnEnemyDeath += BossDead;
        OnPlayerEnterBossRoom?.Invoke(transform, spawnAreaCollider);
    }
    private IEnumerator BuildNavMeshDelayed()
    {
        // TODO: move doors up
        // entrance.DOMoveY(0, .5f);
        yield return new WaitForSeconds(1);
        groundSurface.BuildNavMesh();
    }

    // private void OnTriggerExit(Collider other)
    // {
    //     if(didPlayerEnter && other.CompareTag("Enemy")  && !isBossRoom)
    //     {
    //         enemiesSpawned.Remove(other.GetComponent<Enemy>());
    //     }
    // }

    private IEnumerator SpawnEnemies()
    {
        yield return new WaitForSeconds(2f);
        didRoomStart = true;

        foreach(EnemyWave wave in roomWaves)
        {
            int amount = Mathf.RoundToInt(UnityEngine.Random.Range(wave.amountOfEnemiesMin, wave.amountOfEnemiesMax) * enemiesToSpawnMultiplier);
            for(int i = 0; i < amount; i++)
            {
                int index = UnityEngine.Random.Range(0, wave.enemiesToSpawnInWave.Count);
                Vector3 pos = spawnAreaCollider.GetRandomPointInsideCollider();
                pos.y = 2f;
                while(Physics.OverlapSphere(pos, 1, wallsLayers).Length > 0)
                {
                    pos = spawnAreaCollider.GetRandomPointInsideCollider();
                    pos.y = 2f;
                    yield return null;
                }
                // before spawn effect
                GameObject indicatorObj = Instantiate(enemySpawnIdicatorPrefab, pos, Quaternion.identity);
                OnRoomSpawnEnemy?.Invoke();
                yield return new WaitForSeconds(wave.timeBetweenSpawns / 2);
                Destroy(indicatorObj);
                Enemy enemy = Instantiate(wave.enemiesToSpawnInWave[index], pos, Quaternion.identity).GetComponent<Enemy>();
                enemiesSpawned.Add(enemy);
                enemy.OnEnemyDeath += EnemyDead;
                OnModifierForEnemy?.Invoke(enemyStatModifiers, enemyModifierValue, enemy);
                yield return new WaitForSeconds(wave.timeBetweenSpawns / 2);
            }
            while(enemiesSpawned.Count > 0)
            {
                yield return null;
            }
            yield return new WaitForSeconds(timeBetweenWaves);
        }
        didSpawnEnemies = true;


        // int amount = Mathf.RoundToInt(enemiesToSpawnMultiplier);// * roomIndex);
        // if(amount >= maxEnemiesToSpawn) amount = maxEnemiesToSpawn;
        // for(int i = 0; i < amount; i++)
        // {
        //     int index = UnityEngine.Random.Range(0, enemiesToSpawn.Length);
        //     Vector3 pos = spawnAreaCollider.GetRandomPointInsideCollider();
        //     pos.y = 2f;
        //     while(Physics.OverlapSphere(pos, 1, wallsLayers).Length > 0)
        //     {
        //         pos = spawnAreaCollider.GetRandomPointInsideCollider();
        //         pos.y = 2f;
        //         yield return null;
        //     }
        //     Enemy enemy = Instantiate(enemiesToSpawn[index], pos, Quaternion.identity).GetComponent<Enemy>();
        //     enemiesSpawned.Add(enemy);
        //     enemy.OnEnemyDeath += EnemyDead;
        //     OnModifierForEnemy?.Invoke(enemyStatModifiers, enemyModifierValue, enemy);
        // }
        // didSpawnEnemies = true;
    }
}
