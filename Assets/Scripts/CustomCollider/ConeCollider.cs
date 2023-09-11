using UnityEngine;
using System;

public class ConeCollider : MonoBehaviour
{
    public event Action<Enemy> OnEnemyCollided;

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Enemy"))
        {
            // faze enemies
            OnEnemyCollided?.Invoke(other.GetComponent<Enemy>());
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if(other.CompareTag("Enemy"))
        {
            // faze enemies
            OnEnemyCollided?.Invoke(other.GetComponent<Enemy>());
        }
    }
}
