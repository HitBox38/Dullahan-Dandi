using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class DashEffect : MonoBehaviour
{
    
    [SerializeField] private GameObject[] dashFeetTrails;
    private void Update()
    {
        Debug.Log(transform.parent.forward);
    }

    private void OnEnable()
    {
        PlayerMovement.OnPlayerDash += Dashed;
    }

    private void OnDisable()
    {
        PlayerMovement.OnPlayerDash -= Dashed;
    }

    private void Dashed(float invulnerabilityTime)
    {
        StartCoroutine(EffectTimed(invulnerabilityTime));
    }
    private IEnumerator EffectTimed(float timeToWait)
    {
        if (Helpers.V3AlmostEqual(transform.parent.forward, Vector3.forward.ToIso(), 0.001f) || Helpers.V3AlmostEqual(transform.parent.forward, Vector3.back.ToIso(), 0.001f))
        {
            dashFeetTrails[0].SetActive(true);
        }
        else
        {
            dashFeetTrails[1].SetActive(true);
            dashFeetTrails[2].SetActive(true);
        }
        yield return new WaitForSeconds(timeToWait);
        foreach(GameObject obj in dashFeetTrails)
        {
            obj.SetActive(false);
        }


        
    }

}
