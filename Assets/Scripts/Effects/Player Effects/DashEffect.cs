using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DashEffect : MonoBehaviour
{
    
    [SerializeField] private GameObject[] dashFeetTrails;

    private void Update()
    {
        if(Helpers.V3AlmostEqual(transform.parent.forward, Vector3.forward.ToIso(), 0.001f) || Helpers.V3AlmostEqual(transform.parent.forward, Vector3.forward.ToIso(), 0.001f))
        {
            Debug.Log("is forward");
        }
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
        foreach(GameObject obj in dashFeetTrails)
        {
            obj.SetActive(true);
        }
        yield return new WaitForSeconds(timeToWait);
        foreach(GameObject obj in dashFeetTrails)
        {
            obj.SetActive(false);
        }
    }

}
