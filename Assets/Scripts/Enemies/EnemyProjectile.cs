using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class EnemyProjectile : MonoBehaviour
{
    public event Action<Vector3> OnPlayerHit;
    public event Action<GameObject> OnProjectileHit;

    [SerializeField] private float projectileSpeed = 5;
    [SerializeField] private float lifeTime = 5;
    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        rb.velocity = transform.forward * projectileSpeed;
    }

    private void OnTriggerEnter(Collider collider)
    {
        if(collider.CompareTag("Player"))
        {
            Vector3 impactDir = collider.transform.position - transform.position;
            OnPlayerHit?.Invoke(impactDir.normalized);
        }
        else if(!collider.CompareTag("Enemy"))
        {
            OnProjectileHit?.Invoke(gameObject);
        }
    }
}
