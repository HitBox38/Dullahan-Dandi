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

    private NavMeshAgent navAgent;

    private void Awake()
    {
        
    }

    // Start is called before the first frame update
    void Start()
    {
        // navMesh is being developed by unity its a navigation system so im using that for the enemy
        navAgent = GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void RecieveDamage(float damage, Vector3 impactPoint)
    {
        healthStat.statValue -= damage;
        if(healthStat.statValue <= 0)
        {
            // kill the enemy for now just destory it
            Destroy(gameObject);
        }
    }
}
