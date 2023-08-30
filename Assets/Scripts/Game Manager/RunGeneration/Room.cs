using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Room : MonoBehaviour
{
    public Transform entrance;
    public Transform exit;
    public Transform exitPoint;
    public Transform enterPoint;
    public Transform anchorPoint;
    public bool isLong;
    public bool isCorner;

    [SerializeField] private GameObject[] enemiesToSpawn;
    [SerializeField] private float minRandomPosition;
    [SerializeField] private float maxRandomPosition;

    private bool didPlayerEnter = false;
    private List<Enemy> enemiesSpawned = new();

    private void Update()
    {
        if (didPlayerEnter)
        {
            if(enemiesSpawned.Count <= 0)
            {
                // finished room
                didPlayerEnter = false;

            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(!didPlayerEnter && other.CompareTag("Player"))
        {
            didPlayerEnter = true;
            StartCoroutine(SpawnEnemies());
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if(didPlayerEnter && other.CompareTag("Player"))
        {
            didPlayerEnter = false;
        }
        else if(didPlayerEnter && other.CompareTag("Enemy"))
        {
            enemiesSpawned.Remove(other.GetComponent<Enemy>());
        }
    }

    private IEnumerator SpawnEnemies()
    {
        yield return new WaitForSeconds(2f);
        int index = UnityEngine.Random.Range(0, enemiesToSpawn.Length);
        Vector3 pos = PositionInBounds();
        GameObject enemy = Instantiate(enemiesToSpawn[index], pos, Quaternion.identity);
        enemiesSpawned.Add(enemy.GetComponent<Enemy>());
    }

    private Vector3 PositionInBounds()
    {
        Vector3 toReturn = transform.position;
        toReturn += new Vector3(UnityEngine.Random.Range(minRandomPosition, maxRandomPosition), 0, UnityEngine.Random.Range(minRandomPosition, maxRandomPosition));
        Collider[] colliders = Physics.OverlapSphere(toReturn, 1);
        if(colliders.Length > 0)
        {
            return PositionInBounds();
        }
        return toReturn;
    }
}
