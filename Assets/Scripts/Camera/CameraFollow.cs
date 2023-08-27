using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float speed;
    [SerializeField] private Vector3 offset;
    [Header("Screen Shake")]
    [SerializeField] private float screenShakeDuration = 1;
    [SerializeField] private float screenShakeVibration = 10;
    [SerializeField] private int screenShakeRandomness = 90;

    private Camera cam;

    private void OnEnable()
    {
        if(!target) 
        {
            target = FindObjectOfType<PlayerMovement>().transform;
        }
        cam = Camera.main;
        PlayerHealthManager.OnPlayerHit += ShakeScreen;
    }

    private void OnDisable()
    {
        PlayerHealthManager.OnPlayerHit -= ShakeScreen;
    }

    private void FixedUpdate()
    {
        if(target) 
        {
            transform.position = Vector3.Lerp(transform.position, target.transform.position + offset, speed * Time.fixedDeltaTime);
            // transform.DOMove(target.transform.position + offset, speed * Time.deltaTime); ?? laggy
        }
    }

    private void ShakeScreen()
    {
        cam.DOShakePosition(screenShakeDuration, screenShakeVibration, screenShakeRandomness);
        StartCoroutine(ReturnToOriginalPosDelayed());
    }

    private IEnumerator ReturnToOriginalPosDelayed()
    {
        yield return new WaitForSeconds(screenShakeDuration);
        cam.transform.DOLocalMove(new(0, 0, -10), 0);
    }
}
