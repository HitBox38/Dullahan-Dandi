using System.Collections;
using DG.Tweening;
using EPOOutline;
using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine;

public class DashEffect : MonoBehaviour
{
    
    [SerializeField] private GameObject[] dashFeetTrails;

    [SerializeField] private Color OutlineDashColor;

    [SerializeField] private bool ChangeOutline;
    // private void Update()
    // {
    //     if(Helpers.V3AlmostEqual(transform.parent.forward, Vector3.forward.ToIso(), 0.001f) || Helpers.V3AlmostEqual(transform.parent.forward, Vector3.forward.ToIso(), 0.001f))
    //     {
    //         Debug.Log("is forward");
    //     }
    // }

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
        // enable
        foreach(GameObject obj in dashFeetTrails)
        {
            obj.SetActive(true);
        } 

        if(ChangeOutline) GetComponentInParent<Outlinable>().FrontParameters.DOColor(OutlineDashColor, 0);

        yield return new WaitForSeconds(timeToWait);

        // disable

        foreach(GameObject obj in dashFeetTrails)
        {
            obj.SetActive(false);
        }

        if(ChangeOutline) GetComponentInParent<Outlinable>().FrontParameters.DOColor(Color.clear, 0);
    }

}
