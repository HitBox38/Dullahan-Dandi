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

    public event Action<Room> OnPlayerFinishedRoom;

    // public Transform entrance;
    // public Transform exit;
    // public Transform[] exitPoints;
    // public Transform enterPoint;
    //public Transform anchorPoint;
    // public RoomType roomType;
    public bool isFirstRoom;

    public bool GetIsBossRoom => isBossRoom;
    // public bool GetIsBranchingRoom => isBranchingRoom;
    public int GetRoomIndex => roomIndex;

    [SerializeField] private GameObject[] enemiesToSpawn;
    [SerializeField, Min(1)] private float enemiesToSpawnMultiplierBase;
    [SerializeField] private int maxEnemiesToSpawn;
    [SerializeField] private BoxCollider spawnAreaCollider;
    // [SerializeField] private bool isBranchingRoom = false;
    [SerializeField] private LayerMask wallsLayers;

    private bool isBossRoom = false;
    private Enemy bossEnemy;
    private bool didPlayerEnter = false;
    private bool didRoomStart = false;
    private bool didRoomEnded = false;
    private bool didSpawnEnemies = false;
    private List<Enemy> enemiesSpawned = new();
    private BoxCollider col;
    private List<EnemyStatType> enemyStatModifiers = new();
    private float enemyModifierValue = new();
    private int roomIndex = 1;
    private NavMeshSurface groundSurface;
    private float enemiesToSpawnMultiplier = 1;

    private BspNode roomNode;

    private List<Corridor> roomCorridors = new();
    public List<Corridor> GetRoomCorridors => roomCorridors;

    private void OnEnable()
    {
        col = GetComponent<BoxCollider>();
        StartCoroutine(EnableCoroutine());
    }

    private IEnumerator EnableCoroutine()
    {
        while(roomNode == null)
        {
            yield return null;
        }
        roomIndex = roomNode.TreeLayerIndex;
        // start the room calculation
        CalculateRoom();
        // get modifiers and boss if necessary
        RunsManager.OnModifierForEnemy += EnemyModifiersGetter;
        RunsManager.OnModifierForRoom += SetEnemiesCountMultiplier;
        if(isBossRoom) RunsManager.OnUpdateBoss += ChangeBoss;
    }

    private void OnDisable()
    {
        RunsManager.OnModifierForEnemy -= EnemyModifiersGetter;
        RunsManager.OnModifierForRoom -= SetEnemiesCountMultiplier;
        if(isBossRoom) RunsManager.OnUpdateBoss -= ChangeBoss;
    }

    private void CalculateRoom()
    {
        Vector2 centerOfRoom = roomNode.ToRectInt().center;
        Vector2 sizeOfRoom = roomNode.ToRectInt().size;
        col.size = new(sizeOfRoom.x, 10, sizeOfRoom.y);
        spawnAreaCollider.size  = new(col.size.x - 1f, 8.5f, col.size.z - 1f);
        groundSurface = GetComponentInChildren<NavMeshSurface>();
        groundSurface.size = new(col.size.x, 10, col.size.z);
        groundSurface.center = new(centerOfRoom.x, 0, centerOfRoom.y);
    }

    private void ChangeBoss(Enemy boss)
    {
        enemiesToSpawn[0] = boss.gameObject;
    }

    private void EnemyModifiersGetter(List<EnemyStatType> statModifiers, float modifierValue)
    {
        enemyStatModifiers = statModifiers;
        enemyModifierValue = modifierValue;
    }

    private void SetEnemiesCountMultiplier(float multiplier)
    {
        enemiesToSpawnMultiplier = enemiesToSpawnMultiplierBase * multiplier;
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
        if(!didPlayerEnter && other.CompareTag("Player"))
        {
            StartCoroutine(BuildNavMeshDelayed());
            didPlayerEnter = true;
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

    private IEnumerator SpawnBoss(Transform transform)
    {
        bossEnemy = Instantiate(enemiesToSpawn[0], transform.position + Vector3.up * .2f, Quaternion.identity).GetComponent<Enemy>();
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
        int amount = Mathf.RoundToInt(enemiesToSpawnMultiplier * roomIndex);
        if(amount >= maxEnemiesToSpawn) amount = maxEnemiesToSpawn;
        didRoomStart = true;
        for(int i = 0; i < amount; i++)
        {
            int index = UnityEngine.Random.Range(0, enemiesToSpawn.Length);
            Vector3 pos = spawnAreaCollider.GetRandomPointInsideCollider();
            pos.y = 2f;
            while(Physics.OverlapSphere(pos, 1, wallsLayers).Length > 0)
            {
                pos = spawnAreaCollider.GetRandomPointInsideCollider();
                pos.y = 2f;
                yield return null;
            }
            Enemy enemy = Instantiate(enemiesToSpawn[index], pos, Quaternion.identity).GetComponent<Enemy>();
            enemiesSpawned.Add(enemy);
            enemy.OnEnemyDeath += EnemyDead;
            OnModifierForEnemy?.Invoke(enemyStatModifiers, enemyModifierValue, enemy);
        }
        didSpawnEnemies = true;
    }

    private Vector3 PositionInBounds()
    {
        Bounds bounds = col.bounds;
        Vector3 randomPosition = new(
            UnityEngine.Random.Range(bounds.min.x, bounds.max.x),
            1.5f,
            UnityEngine.Random.Range(bounds.min.z, bounds.max.z)
        );
        
        // Vector3 closestPoint = col.ClosestPoint(randomPosition);
        // return closestPoint;
        return randomPosition;
    }
}
