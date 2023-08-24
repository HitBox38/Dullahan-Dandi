using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[RequireComponent(typeof(Collider))]
public class CustomAttackCollider : MonoBehaviour
{
    [SerializeField] private List<string> tagsToCompare;
    [SerializeField] private LayerMask layerToCompare;
    public event Action<Collider[]> OnCollision;

    private Collider[] collidersToSend;
    private PlayerAttack attackScript;
    private float _currentRadius = 5;

    // private Collider col;

    // public Vector3 GetClosestPoint(Vector3 relative)
    // {
    //     if(!col) col = GetComponent<Collider>();
    //     return col.ClosestPointOnBounds(relative);
    // }

    private void Awake()
    {
        attackScript = FindObjectOfType<PlayerAttack>();
        _currentRadius = attackScript.GetMinColliderRadius;

        attackScript.OnAttackNeedColliderChange += Attack;
    }

    private void OnDestroy()
    {
        attackScript.OnAttackNeedColliderChange -= Attack;
    }

    private void Attack(bool activated)
    {
        if(activated)
        {
            if(attackScript.IsStrongAttack)
            {
                _currentRadius = attackScript.GetMaxColliderRadius;
            }
            else if(_currentRadius + (attackScript.GetCurrentComboNumber / 2) <= attackScript.GetMaxColliderRadius)
            {
                _currentRadius += attackScript.GetCurrentComboNumber / 2;
            }
            collidersToSend = Physics.OverlapSphere(transform.position, _currentRadius, layerToCompare);
            if(collidersToSend.Length > 0)
            {
                OnCollision?.Invoke(collidersToSend);
            }
        }
        else
        {
            _currentRadius = attackScript.GetMinColliderRadius;
        }
    }

    #if UNITY_EDITOR

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, _currentRadius);
    }

    #endif

    // private void OnCollisionEnter(Collision collision)
    // {
    //     foreach(string tag in tagsToCompare)
    //     {
    //         if(collision.collider.CompareTag(tag))
    //         {
    //             collidersToSend.Add(collision.collider);
    //         }
    //     }
    // }

    // private void OnCollisionExit(Collision collision)
    // {
    //     foreach(string tag in tagsToCompare)
    //     {
    //         if(collision.collider.CompareTag(tag))
    //         {
    //             collidersToSend.Remove(collision.collider);
    //         }
    //     }
    // }


    // private void OnTriggerEnter(Collider other)
    // {
    //     foreach(string tag in tagsToCompare)
    //     {
    //         if(other.CompareTag(tag))
    //         {
    //             collidersToSend.Add(other);
    //         }
    //     }
    // }

    // private void OnTriggerExit(Collider other)
    // {
    //     foreach(string tag in tagsToCompare)
    //     {
    //         if(other.CompareTag(tag))
    //         {
    //             collidersToSend.Remove(other);
    //         }
    //     }
    // }
}
