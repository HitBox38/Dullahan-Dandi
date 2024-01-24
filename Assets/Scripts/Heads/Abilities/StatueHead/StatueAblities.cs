using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using DG.Tweening;

public class StatueAblities : HeadAbilityBase
{
    public static event Action<Enemy, float, Vector3, Transform> OnActiveHit;

    private event Action OnEnableHead;

    [Space(10)]
    [Header("Statue Head Properties")]
    [Header("Passive Ability")]
    [SerializeField] private List<PlayerStatsType> statsToEffect;
    [Header("Active Ability")]
    [SerializeField] private float throwBasePowerUpDirectionMultiplier = .5f;
    //[SerializeField] private float maxThrowingPowerMagnitude = 4;
    [SerializeField] private float maxThrowingPowerReachedDivider = 3;
    [SerializeField] private float maxThrowingPowerMagnitudeForBoost = 4;
    [SerializeField] private float throwingPowerBoost = 4;
    [SerializeField] private float thrownReturnSpeed = 1.5f;
    [SerializeField] private float aimAssistRotationSpeed = 60;
    [SerializeField] private Transform pointerArrowImageParent;

    private Rigidbody rb;
    private Collider col;
    private Vector3 _lookingInput = Vector3.zero;
    private bool drawAimAssist = false;
    private bool isThrown = false;
    private float playerDamageStat = 0;
    private Coroutine returnCoroutine;
    private Coroutine aimSoundCoroutine;
    private Coroutine impactSoundCoroutine;

    private void OnEnable()
    {
        InputManager.OnLookInput += ChangeLookInput;
        OnEnableHead += StartTheStartFunction;
        OnEnableHead?.Invoke();
        OnEnableHead -= StartTheStartFunction;
        SceneController.OnSceneMove += SceneMoved;
    }

    private void OnDisable()
    {
        InputManager.OnLookInput -= ChangeLookInput;
        SceneController.OnSceneMove -= SceneMoved;
    }

    private void SceneMoved(int i)
    {
        if (returnCoroutine != null) StopCoroutine(returnCoroutine);
    }

    private void StartTheStartFunction()
    {
        StartCoroutine(Start());
    }

    protected override IEnumerator Start()
    {
        StartCoroutine(base.Start());
        yield return new WaitForSeconds(PlayerDataManager.Instance.GetRecieverLoadDelay);
        PassiveModifierRemove(); // remove previous buffs before initilaizing head
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
        yield return null;
    }

    private void ChangeLookInput(Vector3 input)
    {
        _lookingInput = input;
    }

    protected override void ActiveAbility(bool releasedButton)
    {
        if(isThrown || returnCoroutine != null) return;
        // throw mechanic   
        if(releasedButton)
        {
            transform.SetParent(null);
            rb.isKinematic = false;
            col.isTrigger = false;
            Vector3 dirToThrow = (_lookingInput - transform.position).normalized;//_lookingInput.normalized;
            dirToThrow.y = 0;
            if(dirToThrow.magnitude < maxThrowingPowerMagnitudeForBoost) dirToThrow *= throwingPowerBoost;
            //if(dirToThrow.magnitude > maxThrowingPowerMagnitude) dirToThrow /= maxThrowingPowerReachedDivider;
            dirToThrow /= maxThrowingPowerReachedDivider;
            rb.velocity = dirToThrow * activeAbilityPower + Vector3.up * throwBasePowerUpDirectionMultiplier;
            drawAimAssist = false;
            isThrown = true;
        }
        else 
        {
            // aiming the head
            drawAimAssist = true;
        }
    }

    protected override void Update()
    {
        base.Update();
        if(drawAimAssist)
        {
            if(!pointerArrowImageParent.gameObject.activeInHierarchy)
            {
                pointerArrowImageParent.gameObject.SetActive(true);
                aimSoundCoroutine = StartCoroutine(AimSound());
            }

            aimSoundCoroutine??= StartCoroutine(AimSound());
            
            //Vector3 start = playerTransform.position;
            Vector3 dirToThrow = (_lookingInput - transform.position).normalized;//_lookingInput;
            dirToThrow.y = 0;
            // Debug.DrawLine(start, start + _lookingInput, Color.white);

            // Calculate the rotation direction
            Vector3 rotationDirectionForward = Vector3.RotateTowards(pointerArrowImageParent.forward, dirToThrow, aimAssistRotationSpeed * Time.deltaTime, 0.0f);
            Vector3 rotationDirectionUpward = Vector3.RotateTowards(pointerArrowImageParent.up, -Camera.main.transform.forward, aimAssistRotationSpeed * Time.deltaTime, 0.0f);
            pointerArrowImageParent.rotation = Quaternion.LookRotation(rotationDirectionForward, rotationDirectionUpward);
        }
        else if(pointerArrowImageParent.gameObject.activeInHierarchy)
        {
            pointerArrowImageParent.gameObject.SetActive(false);
        }

        if(transform.position.y <= - 500) 
        {
            rb.isKinematic = true;
            rb.velocity = Vector3.zero;
            col.isTrigger = true;
            transform.SetParent(playerTransform.GetChild(0).GetChild(2), false);
            transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            isThrown = false;
        }
    }

    private IEnumerator AimSound()
    {
        MakeSound("StoneAimAssist");
        yield return new WaitForSeconds(1.656f);
        impactSoundCoroutine = null;
    }

    protected override void PassiveAbility(bool activatePassive)
    {
        // adds toughness
        if(activatePassive)
        {
            if(!playerTransform && transform.parent) playerTransform = transform.parent.parent.parent;
            else if(!transform.parent) Debug.LogError("No Parent!");
            PassiveModifiersEffects(statsToEffect, passiveAbilityPower);
            foreach(PlayerStat stat in playerTransform.GetComponent<PlayerStatsManager>().AllPlayerStats)
            {
                if(stat.statType == PlayerStatsType.Power)
                {
                    playerDamageStat = stat.StatValue;
                }
            }
        }
        else
        {
            PassiveModifierRemove();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.collider.CompareTag("Enemy"))
        {
            // damage the enemy
            Vector3 impact = collision.collider.transform.position - collision.GetContact(0).point;
            OnActiveHit?.Invoke(collision.collider.GetComponent<Enemy>(), playerDamageStat * .1f * rb.velocity.magnitude, impact.normalized * 5, playerTransform);
        }
        if (!collision.collider.CompareTag("Player")) // every thing else other than the player and enemies
        {
            if(returnCoroutine == null) impactSoundCoroutine??= StartCoroutine(ImpactSound());
            // start return to player
            returnCoroutine ??= StartCoroutine(ReturnToPlayer());
        }
    }

    private IEnumerator ImpactSound()
    {
        MakeSound("StoneImpact");
        yield return new WaitForSeconds(1.33f);
        impactSoundCoroutine = null;
    }

    private IEnumerator ReturnToPlayer()
    {
        yield return new WaitForSeconds(activeGrowTimeMultiplier / 2);
        rb.velocity = Physics.gravity * -0.75f;
        MakeSound("StoneReturn");
        yield return new WaitForSeconds(activeGrowTimeMultiplier / 2);
        rb.DOLookAt((playerTransform.position - transform.position).normalized, activeGrowTimeMultiplier / 2);
        yield return new WaitForSeconds(activeGrowTimeMultiplier / 2);
        float timer = 0;
        float speedMultiplier = 1;
        while(!Helpers.V3AlmostEqual(playerTransform.position, transform.position, 0.15f))
        {
            rb.velocity = speedMultiplier * thrownReturnSpeed * (playerTransform.position - transform.position).normalized;
            speedMultiplier += Time.fixedDeltaTime * 5;
            timer += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
            if(timer >= activeGrowTimeMultiplier / 2) break;
        }
        rb.isKinematic = true;
        col.isTrigger = true;
        transform.SetParent(playerTransform.GetChild(0).GetChild(2), false);
        transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        rb.velocity = Vector3.zero;
        isThrown = false;
        returnCoroutine = null;
    }

}
