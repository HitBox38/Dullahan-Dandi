using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class EnemyHit
{
    public static event Action<float, Vector3> OnEnemyHitPlayer;

    public EnemyHit(float damage, Vector3 impactDir)
    {
        OnEnemyHitPlayer.Invoke(damage, impactDir);
    }
}

public enum EnemyStatType
{
    Health,
    Speed,
    Strength
}

[System.Serializable]
public class EnemyStat
{
    public float statValue;
    public float statMaxValue;
    public EnemyStatType statType;
    public List<EnemyStatModifier> activeModifiers;
}

[System.Serializable]
public class EnemyStatModifier
{
    public EnemyStatType modifierStatType;
    public float modifierValue;
    public int modifierSceneCounter;
    public EnemyStatModifier(EnemyStatType modType, float modValue)
    {
        modifierStatType = modType;
        modifierValue = modValue;
    }
}

[RequireComponent(typeof(NavMeshAgent)), RequireComponent(typeof(Rigidbody))]
public class Enemy : MonoBehaviour
{
    public static event Action OnEnemyDied;
    public event Action<Enemy> OnEnemyDeath;
    // public event Action<Enemy, float, float> OnEnemyGotHit;
    public static event Action<float, Vector3> OnEnemyHit;
    // protected virtual event Action<float, Vector3> OnChildEnemyHit;

    [Header("Health Bar")]
    [SerializeField] protected Image healthBarFill;
    [Header("Stats")]
    [SerializeField] protected EnemyStat healthStat;
    [SerializeField] protected EnemyStat speedStat;
    [SerializeField] protected EnemyStat strengthStat;
    [Space(5)]
    [SerializeField] protected float attackStumbledTime = .5f;
    [SerializeField] protected float attackedPushBackMutliplier = 2;
    // [SerializeField] protected float headFazedTime = 2;
    [Space(5)]
    [SerializeField] private float playerScannerRadius = 5f;
    [SerializeField] protected LayerMask playerLayer;
    [SerializeField] private float targetUpdateDelay = 0.2f;
    [SerializeField] protected float attackPushBackMulitplier = 2;

    protected Transform target;
    protected Rigidbody rb;
    protected bool enemyFazed;

    public List<EnemyStat> AllEnemyStats {get; protected set;} = new();

    protected bool CanMove = true;

    protected Vector3 targetPosition;

    private NavMeshAgent navAgent;

    protected virtual void Awake()
    {
        AllEnemyStats.Add(healthStat);
        AllEnemyStats.Add(speedStat);
        AllEnemyStats.Add(strengthStat);

        PlayerAttack.OnEnemyHit += PlayerAttacked;
        Room.OnModifierForEnemy += GameRunsModifierEffectEnemy;
        StatueAblities.OnActiveHit += PlayerAttacked;
        SkullHeadAbilities.OnActiveHit += PlayerSkullHead;
        PumkinHeadAbilites.OnPumkinHit += PlayerPumkinHead;
        DeathPriestBoss.OnBossActiveBuff += BossBuff;
        EnemyHit.OnEnemyHitPlayer += EnemyGiveDamage;
    }

    protected virtual void OnDestroy()
    {
        PlayerAttack.OnEnemyHit -= PlayerAttacked;
        Room.OnModifierForEnemy -= GameRunsModifierEffectEnemy;
        StatueAblities.OnActiveHit -= PlayerAttacked;
        SkullHeadAbilities.OnActiveHit -= PlayerSkullHead;
        PumkinHeadAbilites.OnPumkinHit -= PlayerPumkinHead;
        DeathPriestBoss.OnBossActiveBuff -= BossBuff;
        EnemyHit.OnEnemyHitPlayer -= EnemyGiveDamage;
    }

    // Start is called before the first frame update
    protected virtual IEnumerator Start()
    {
        yield return new WaitForSeconds(PlayerDataManager.Instance.GetRecieverLoadDelay);
        // navMesh is being developed by unity its a navigation system so im using that for the enemy
        navAgent = GetComponent<NavMeshAgent>();
        rb = GetComponent<Rigidbody>();

        navAgent.speed = speedStat.statValue;

        StartCoroutine(MoveCoroutine());
    }

    private IEnumerator MoveCoroutine()
    {
        while(true)
        {
            if(!gameObject) break;
            yield return new WaitForFixedUpdate();
            if(CanMove && !enemyFazed && !SceneController.GamePaused)
            {
                if(!navAgent.enabled)
                {
                    navAgent.enabled = true;
                }

                if(!target)
                {
                    Collider[] playerScanner = Physics.OverlapSphere(transform.position, playerScannerRadius, playerLayer);
                    if(playerScanner.Length > 0)
                    {
                        target = playerScanner[0].transform;
                    }
                }
                else 
                {
                    if(targetPosition != null && navAgent != null) navAgent.SetDestination(targetPosition);
                    rb.velocity = Vector3.zero;
                    yield return new WaitForSeconds(targetUpdateDelay);
                }
            }
            else
            {
                if(navAgent.enabled)
                {
                    navAgent.enabled = false;
                }
            }
        }
    }

    private void PlayerAttacked(Enemy enemy, float damage, Vector3 impactDirection, Transform playerTransform)
    {
        if(enemy == this && gameObject)
        {   
            StartCoroutine(RecieveDamage(damage, impactDirection));
            if(!target) target = playerTransform;
        } 
    }

    private IEnumerator RecieveDamage(float damage, Vector3 impactDir)
    {
        if(!gameObject) yield break;
        healthStat.statValue -= damage;
        healthBarFill.fillAmount = healthStat.statValue / healthStat.statMaxValue;
        // OnEnemyGotHit?.Invoke(this, healthStat.statValue, healthStat.statMaxValue);
        if(healthStat.statValue <= 0)
        {
            OnEnemyDeath?.Invoke(this);
            OnEnemyDied?.Invoke();
            // transform.position = new Vector3(0, -150, 0); // moving it from the scene
            // kill the enemy for now just destory it
            yield return new WaitForEndOfFrame();
            Destroy(gameObject);
            yield break;
        }
        // add pushback to enemy
        StartCoroutine(PushEnemy(impactDir));
    }

    private void PlayerSkullHead(Enemy enemy, float damage, Transform playerTransform, float time)
    {
        if(enemy == this && gameObject && !enemyFazed)
        {
            StartCoroutine(EnemyFazed(time));
            StartCoroutine(DamageEnemyOverTime(damage, .33f));
        }
    }

    private void PlayerPumkinHead(Enemy enemy, Vector3 impactDir)
    {
        if(enemy == this && gameObject)
        {
            // add pushback to enemy
            StartCoroutine(PushEnemy(impactDir));
        }
    }

    private IEnumerator PushEnemy(Vector3 impactDir)
    {
        while(enemyFazed)
        {
            yield return new WaitForEndOfFrame();
            if(!gameObject) yield break;
        }
        if(!enemyFazed) CanMove = false;
        rb.velocity = impactDir * attackedPushBackMutliplier;
        yield return new WaitForSeconds(attackStumbledTime);
        if(!enemyFazed) CanMove = true;
    }

    private void EnemyGiveDamage(float damage, Vector3 impactDirection)
    {
        OnEnemyHit?.Invoke(damage, impactDirection);
    }

    private IEnumerator EnemyFazed(float time)
    {
        CanMove = false;
        enemyFazed = true;
        yield return new WaitForSeconds(time);
        CanMove = true;
        enemyFazed = false;
    }

    private IEnumerator DamageEnemyOverTime(float damage, float delay)
    {
        while(enemyFazed)
        {
            yield return new WaitForSeconds(delay);
            StartCoroutine(RecieveDamage(damage, Vector3.zero));
        }
    }

    // to be replaced with the spawner doing this
    private void GameRunsModifierEffectEnemy(List<EnemyStatType> types, float value, Enemy enemy)
    {
        if(enemy != this) return;
        foreach(EnemyStatType type in types)
        {
            foreach(EnemyStat stat in AllEnemyStats)
            {
                if(type == stat.statType)
                {
                    if(stat.statValue * value >= stat.statMaxValue)
                    {
                        stat.statValue = stat.statMaxValue;
                    }
                    else
                    {
                        stat.statValue *= value;
                        stat.activeModifiers.Add(new EnemyStatModifier(type, value));
                    }
                }
            }
        }
    }

    private void BossBuff(Enemy enemy, List<EnemyStatType> types, float value)
    {
        if(enemy != this) return;
        foreach(EnemyStatType type in types)
        {
            foreach(EnemyStat stat in AllEnemyStats)
            {
                if(type == stat.statType)
                {
                    if(stat.statValue + value >= stat.statMaxValue)
                    {
                        stat.statValue = stat.statMaxValue;
                        stat.activeModifiers.Add(new EnemyStatModifier(type, value));
                    }
                    else
                    {
                        stat.statValue += value;
                        stat.activeModifiers.Add(new EnemyStatModifier(type, value));
                    }
                }
            }
        }
    }
}
