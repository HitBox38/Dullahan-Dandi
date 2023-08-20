using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[System.Serializable]
public class EnemyStat
{
    public float statValue;
    public float statMaxValue;

    public EnemyStat(float value, float maxValue)
    {
        statValue = value;
        statMaxValue = maxValue;
    }
}

[RequireComponent(typeof(NavMeshAgent)), RequireComponent(typeof(Rigidbody))]
public class Enemy : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] protected EnemyStat healthStat;
    [SerializeField] protected EnemyStat speedStat;
    [SerializeField] protected EnemyStat strengthStat;
    [Space(5)]
    [SerializeField] protected float attackStumbledTime = .5f;
    [SerializeField] private float attackedPushBackMutliplier = 2;
    [Space(5)]
    [SerializeField] private float playerScannerRadius = 5f;
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private float targetUpdateDelay = 0.2f;
    protected Transform target;
    protected Rigidbody rb;

    protected bool CanMove {get; private set;} = true;

    private NavMeshAgent navAgent;

    private void Awake()
    {
        PlayerAttack.OnEnemyHit += PlayerAttacked;
    }

    private void OnDestroy()
    {
        PlayerAttack.OnEnemyHit -= PlayerAttacked;
    }

    // Start is called before the first frame update
    void Start()
    {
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
            yield return new WaitForFixedUpdate();
            if(CanMove)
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
                    navAgent.SetDestination(target.position);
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
        if(enemy == this)
        {   
            StartCoroutine(RecieveDamage(damage, impactDirection));
            if(!target) target = playerTransform;
        } 
    }

    private IEnumerator RecieveDamage(float damage, Vector3 impactDir)
    {
        healthStat.statValue -= damage;
        if(healthStat.statValue <= 0)
        {
            transform.position = new Vector3(0, -150, 0); // moving it from the scene
            // kill the enemy for now just destory it
            yield return new WaitForEndOfFrame();
            Destroy(gameObject);
        }
        // add pushback to enemy
        CanMove = false;
        rb.velocity = impactDir * attackedPushBackMutliplier;
        yield return new WaitForSeconds(attackStumbledTime);
        CanMove = true;
    }
}
