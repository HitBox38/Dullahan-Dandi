using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using DG.Tweening;
using Unity.VisualScripting;

public class DeathPriestBoss : Enemy
{
    public static event Action<Enemy, List<EnemyStatType>, float> OnBossActiveBuff;
    //protected override event Action<float, Vector3> OnChildEnemyHit;

    [Header("Death Priest Boss Properties")]
    [SerializeField] private float attackReloadTime = 1f;
    [SerializeField] private GameObject attackProjectilePrefab;
    [SerializeField] private GameObject bossBarParent;
    [Header("Spawning Troops")]
    [SerializeField] private GameObject enemyToSpawnPrefab;
    [SerializeField] private float enemySpawnRateTime;
    [SerializeField] private float enemySpawnRadius = 5;
    [SerializeField] private float enemysMaxSpawned;
    [Header("Buffing Troops")]
    [SerializeField] private float enemyBuffReloadTime;
    [SerializeField] private List<EnemyStatType> typesOfBuff;
    [SerializeField] private float enemyBuffAmount = 10;
    [Header("Boss Movement")]
    [SerializeField] private float timeBetweenMoving = 5;

    private Coroutine attackCoroutine = null;
    private bool canAttack = false;
    private BoxCollider roomCollider;
    private List<Enemy> troopsSpawned = new();

    protected override void Awake()
    {
        base.Awake();
        Room.OnPlayerEnterBossRoom += StartBossBattle;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        foreach(Enemy troop in troopsSpawned)
        {
            troop.OnEnemyDeath -= RemoveTroopFromList;
            if(troop.gameObject) Destroy(troop.gameObject);
        }
        troopsSpawned.Clear();
    }

    private void StartBossBattle(Transform playerTransform, BoxCollider roomCol)
    {
        if(!target)
        {
            // start boss battle
            target = playerTransform;
            roomCollider = roomCol;
            StartCoroutine(SpawnTroops());
            StartCoroutine(GiveBuffs());
            StartCoroutine(MoveRoutine());
            Room.OnPlayerEnterBossRoom -= StartBossBattle;
            bossBarParent.SetActive(true);
        }
    }

    // Update is called once per frame
    private void Update()
    {
        if(target && !SceneController.GamePaused)
        {
            // in boss fight
            if(canAttack)
            {
                // start attack
                attackCoroutine ??= StartCoroutine(AttackRoutine());
            }

            canAttack = troopsSpawned.Count >= enemysMaxSpawned;
        }
    }

    private IEnumerator MoveRoutine()
    {
        yield return new WaitForSeconds(timeBetweenMoving);
        // move to a random pos
        Vector3 randPos = roomCollider.GetRandomPointInsideCollider();
        randPos.y = transform.position.y;
        transform.position = randPos;
        Vector3 lookPoint = target.position;
        lookPoint.y = transform.position.y;
        transform.LookAt(lookPoint);
        if(healthStat.statValue > 0) StartCoroutine(MoveRoutine());
    }

    private IEnumerator AttackRoutine()
    {
        // shoot knive
        EnemyProjectile kniveProjectile = Instantiate(attackProjectilePrefab, transform.position, Quaternion.identity).GetComponent<EnemyProjectile>();
        kniveProjectile.transform.DOLookAt(target.position, 0);
        kniveProjectile.OnPlayerHit += ProjectileHitPlayer;
        kniveProjectile.OnProjectileHit += DestroyProjectile;
        yield return new WaitForSeconds(attackReloadTime);
        attackCoroutine = null;
    }

    private IEnumerator SpawnTroops()
    {
        if(healthStat.statValue <= 0) yield break;
        yield return new WaitForSeconds(enemySpawnRateTime);
        if(troopsSpawned.Count >= enemysMaxSpawned)
        {
            StartCoroutine(SpawnTroops());
            yield break;
        } 
        Vector3 randOffset = new(UnityEngine.Random.Range(-enemySpawnRadius, enemySpawnRadius + 1), 0, UnityEngine.Random.Range(-enemySpawnRadius, enemySpawnRadius + 1)); // not so far away so no falling off map
        Enemy enemySpawned = Instantiate(enemyToSpawnPrefab, transform.position + randOffset, Quaternion.identity).GetComponent<Enemy>();
        troopsSpawned.Add(enemySpawned);
        enemySpawned.OnEnemyDeath += RemoveTroopFromList;
        if(healthStat.statValue > 0) StartCoroutine(SpawnTroops());
    }

    private IEnumerator GiveBuffs()
    {
        if(healthStat.statValue <= 0) yield break;
        yield return new WaitForSeconds(enemyBuffReloadTime);
        if(troopsSpawned.Count <= 0)
        {
            StartCoroutine(GiveBuffs());
            yield break;
        }
        foreach(Enemy troop in troopsSpawned)
        {
            OnBossActiveBuff?.Invoke(troop, typesOfBuff, enemyBuffAmount);
        }
        if(healthStat.statValue > 0) StartCoroutine(GiveBuffs());
    }

    private void RemoveTroopFromList(Enemy deadEnemy)
    {
        if(!gameObject) return;
        troopsSpawned.Remove(deadEnemy);
        deadEnemy.OnEnemyDeath -= RemoveTroopFromList;
    }

    private void ProjectileHitPlayer(Vector3 impactDirection)
    {
        EnemyHit hit = new(strengthStat.statValue, impactDirection * attackPushBackMulitplier);
        //OnChildEnemyHit?.Invoke(strengthStat.statValue, impactDirection * attackPushBackMulitplier);
    }
    private void DestroyProjectile(GameObject projectileObject)
    {
        EnemyProjectile kniveProjectile = projectileObject.GetComponent<EnemyProjectile>();
        kniveProjectile.OnPlayerHit -= ProjectileHitPlayer;
        kniveProjectile.OnProjectileHit -= DestroyProjectile;
        Destroy(projectileObject, 0.05f);
    }
}
