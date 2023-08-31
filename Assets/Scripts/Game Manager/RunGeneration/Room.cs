using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using System;
using Unity.AI.Navigation;

public class Room : MonoBehaviour
{
    public static event Action<List<EnemyStatType>, float, Enemy> OnModifierForEnemy;

    public static event Action<Transform> OnPlayerEnterBossRoom;
    public static event Action<Room> OnPlayerDeafetBossRoom;

    public event Action<Room> OnPlayerFinishedRoom;

    public Transform entrance;
    public Transform exit;
    public Transform exitPoint;
    public Transform enterPoint;
    public Transform anchorPoint;
    public bool isLong;
    public bool isFirstRoom;

    public bool GetIsBossRoom => isBossRoom;

    [SerializeField] private GameObject[] enemiesToSpawn;
    [SerializeField] private float minRandomPosition;
    [SerializeField] private float maxRandomPosition;
    [SerializeField, Min(1)] private int minEnemiesToSpawn;
    [SerializeField] private int maxEnemiesToSpawn;
    [SerializeField] private BoxCollider spawnAreaCollider;
    [SerializeField] private bool isBossRoom = false;
    [SerializeField] private LayerMask wallsLayers;
    private Enemy bossEnemy;
    private bool didPlayerEnter = false;
    private bool didRoomStart = false;
    private bool didRoomEnded = false;
    private List<Enemy> enemiesSpawned = new();
    private BoxCollider col;
    private List<EnemyStatType> enemyStatModifiers = new();
    private float enemyModifierValue = new();

    private NavMeshSurface groundSurface;

    private void OnEnable()
    {
        RunsManager.OnModifierForEnemy += EnemyModifiersGetter;
    }

    private void OnDisable()
    {
        RunsManager.OnModifierForEnemy -= EnemyModifiersGetter;
    }

    private void EnemyModifiersGetter(List<EnemyStatType> statModifiers, float modifierValue)
    {
        enemyStatModifiers = statModifiers;
        enemyModifierValue = modifierValue;
    }

    private IEnumerator Start()
    {
        col = GetComponent<BoxCollider>();
        groundSurface = GetComponentInChildren<NavMeshSurface>();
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
        if (didPlayerEnter && !isBossRoom && didRoomStart)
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
            if(!isBossRoom && !isFirstRoom)
            {
                StartCoroutine(SpawnEnemies());
            }
            else if(isBossRoom && !isFirstRoom)
            {
                bossEnemy = Instantiate(enemiesToSpawn[0], transform.position + Vector3.up * .2f, Quaternion.identity).GetComponent<Enemy>();
                bossEnemy.OnEnemyDeath += BossDead;
                OnPlayerEnterBossRoom?.Invoke(other.transform);
            }
        }
    }

    private IEnumerator BuildNavMeshDelayed()
    {
        yield return new WaitForSeconds(1);
        entrance.DOMoveY(0, 1);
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
        int amount = UnityEngine.Random.Range(minEnemiesToSpawn, maxEnemiesToSpawn);
        didRoomStart = true;
        for(int i = 0; i < amount; i++)
        {
            int index = UnityEngine.Random.Range(0, enemiesToSpawn.Length);
            // Vector3 pos = PositionInBounds(); old method
            Vector3 pos = spawnAreaCollider.GetRandomPointInsideCollider();
            Debug.Log($"{gameObject} -> {pos}");
            pos.y = 1.5f;
            while(Physics.SphereCast(pos, .33f, Vector3.up, out RaycastHit hitInfo, wallsLayers))
            {
                pos = spawnAreaCollider.GetRandomPointInsideCollider();
                yield return null;
            }
            Enemy enemy = Instantiate(enemiesToSpawn[index], pos, Quaternion.identity).GetComponent<Enemy>();
            enemiesSpawned.Add(enemy);
            enemy.OnEnemyDeath += EnemyDead;
            OnModifierForEnemy?.Invoke(enemyStatModifiers, enemyModifierValue, enemy);
        }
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
