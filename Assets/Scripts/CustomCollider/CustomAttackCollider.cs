using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[RequireComponent(typeof(Collider))]
public class CustomAttackCollider : MonoBehaviour
{
    [SerializeField] private List<string> tagsToCompare;
    [SerializeField] private float radiusTemp = 5;
    [SerializeField] private LayerMask layerToCompare;
    public event Action<Collider[]> OnCollision;

    private Collider[] collidersToSend;

    // private Collider col;

    // public Vector3 GetClosestPoint(Vector3 relative)
    // {
    //     if(!col) col = GetComponent<Collider>();
    //     return col.ClosestPointOnBounds(relative);
    // }

    private void Update()
    {
        collidersToSend = Physics.OverlapSphere(transform.position, radiusTemp, layerToCompare);
        if(collidersToSend.Length > 0)
        {
            OnCollision?.Invoke(collidersToSend);
        } 
    }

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
