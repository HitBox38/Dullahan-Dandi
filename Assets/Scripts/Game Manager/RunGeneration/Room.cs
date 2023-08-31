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

    public event Action<Room> OnPlayerFinishedRoom;

    public Transform entrance;
    public Transform exit;
    public Transform exitPoint;
    public Transform enterPoint;
    public Transform anchorPoint;
    public bool isLong;
    public bool isFirstRoom;

    [SerializeField] private GameObject[] enemiesToSpawn;
    [SerializeField] private float minRandomPosition;
    [SerializeField] private float maxRandomPosition;
    [SerializeField, Min(1)] private int minEnemiesToSpawn;
    [SerializeField] private int maxEnemiesToSpawn;
    [SerializeField] private bool isBossRoom = false;
    private Enemy bossEnemy;
    private bool didPlayerEnter = false;
    private bool didRoomStart = false;
    private List<Enemy> enemiesSpawned = new();
    private Collider col;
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
        col = GetComponent<Collider>();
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
                OnPlayerFinishedRoom?.Invoke(this);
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
            entrance.DOMoveY(0, 0);
            groundSurface.BuildNavMesh();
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
            Vector3 pos = PositionInBounds();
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
            UnityEngine.Random.Range(bounds.min.x + 1, bounds.max.x - 1),
            1.5f,
            UnityEngine.Random.Range(bounds.min.z + 1, bounds.max.z - 1)
        );
        Vector3 closestPoint = col.ClosestPoint(randomPosition);
        return closestPoint;
    }
}
