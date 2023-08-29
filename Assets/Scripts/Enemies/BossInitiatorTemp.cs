using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class BossInitiatorTemp : MonoBehaviour
{
    public static event Action<Transform> OnPlayerEnterRoomTemp;

    private bool didEnter = false;

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player") && !didEnter) 
        {
            OnPlayerEnterRoomTemp?.Invoke(other.transform);
            didEnter = true;
        }
    }
}
