using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[RequireComponent(typeof(Collider))]
public class CustomAttackCollider : MonoBehaviour
{
    [SerializeField] private List<string> tagsToCompare;
    public event Action<Collider> OnCollision;

    private Collider col;

    public Vector3 GetClosestPoint(Vector3 relative)
    {
        if(!col) col = GetComponent<Collider>();
        return col.ClosestPointOnBounds(relative);
    }

    private void OnCollisionStay(Collision collision)
    {
        foreach(string tag in tagsToCompare)
        {
            if(collision.collider.CompareTag(tag))
            {
                OnCollision?.Invoke(collision.collider);
            }
        }

    }

    private void OnTriggerStay(Collider other)
    {
        foreach(string tag in tagsToCompare)
        {
            if(other.CompareTag(tag))
            {
                OnCollision?.Invoke(other);
            }
        }
    }
}
