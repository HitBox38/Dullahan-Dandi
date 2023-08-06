using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float speed;
    [SerializeField] private Vector3 offset;

    void FixedUpdate()
    {
        if(!target) 
        {
            target = FindObjectOfType<PlayerMovemnet>().transform;
        }
        else 
        {
            transform.position = Vector3.Lerp(transform.position, target.transform.position + offset, speed * Time.deltaTime);
        }
    }
}
