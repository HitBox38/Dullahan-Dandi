using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using DG.Tweening;
using UnityEngine.UI;

public class DeathPriestBoss : Enemy
{
    public static event Action<Enemy, List<EnemyStatType>, float> OnBossActiveBuff;
    protected override event Action<float, Vector3> OnChildEnemyHit;

    [Header("Death Priest Boss Properties")]
    [SerializeField] private float attackReloadTime = 1f;
    [SerializeField] private GameObject attackProjectilePrefab;
    [SerializeField] private GameObject enemyToSpawnPrefab;
    [SerializeField] private float enemySpawnRateTime;
    [SerializeField] private float enemySpawnRadius = 5;
    [SerializeField] private float enemysMaxSpawned;
    [SerializeField] private float enemyBuffReloadTime;
    [SerializeField] private List<EnemyStatType> typesOfBuff;
    [SerializeField] private float enemyBuffAmount = 10;
    [SerializeField] private GameObject bossBarParent;

    private Coroutine attackCoroutine = null;
    private bool canAttack = false;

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

    private void StartBossBattle(Transform playerTransform)
    {
        if(!target)
        {
            // start boss battle
            target = playerTransform;
            StartCoroutine(SpawnTroops());
            StartCoroutine(GiveBuffs());
            BossInitiatorTemp.OnPlayerEnterRoomTemp -= StartBossBattle;
            bossBarParent.SetActive(true);
        }
    }

    // Update is called once per frame
    private void Update()
    {
        if(target)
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
        // TODO: replace position with room bounds checker
        if(troopsSpawned.Count >= enemysMaxSpawned)
        {
            StartCoroutine(SpawnTroops());
            yield break;
        } 
        Vector3 randOffset = new(UnityEngine.Random.Range(-enemySpawnRadius, enemySpawnRadius), 0, UnityEngine.Random.Range(-enemySpawnRadius, enemySpawnRadius)); // not so far away so no falling off map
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
        OnChildEnemyHit?.Invoke(strengthStat.statValue, impactDirection * attackPushBackMulitplier);
    }
    private void DestroyProjectile(GameObject projectileObject)
    {
        EnemyProjectile kniveProjectile = projectileObject.GetComponent<EnemyProjectile>();
        kniveProjectile.OnPlayerHit -= ProjectileHitPlayer;
        kniveProjectile.OnProjectileHit -= DestroyProjectile;
        Destroy(projectileObject, 0.05f);
    }
}
