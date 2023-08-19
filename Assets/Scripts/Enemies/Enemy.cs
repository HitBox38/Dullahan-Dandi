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

public class Enemy : MonoBehaviour
{
    [SerializeField] private EnemyStat healthStat;
    [SerializeField] private EnemyStat speedStat;
    [SerializeField] private EnemyStat strengthStat;

    [SerializeField] private float attackStumbledTime = .5f;

    private NavMeshAgent navAgent;

    protected Rigidbody rb;

    public bool CanMove {get; private set;} = true;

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
    }

    private void PlayerAttacked(Enemy enemy, float damage, Vector3 impactDirection)
    {
        if(enemy = this) StartCoroutine(RecieveDamage(damage, impactDirection));
    }

    private IEnumerator RecieveDamage(float damage, Vector3 impactDir)
    {
        healthStat.statValue -= damage;
        if(healthStat.statValue <= 0)
        {
            // kill the enemy for now just destory it
            Destroy(gameObject);
        }
        // add pushback to enemy
        CanMove = false;
        rb.AddForce(impactDir, ForceMode.Impulse);
        yield return new WaitForSeconds(attackStumbledTime);
        CanMove = true;
    }
}
