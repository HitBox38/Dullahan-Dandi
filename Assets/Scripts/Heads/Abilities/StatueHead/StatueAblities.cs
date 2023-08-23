using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using DG.Tweening;

[System.Serializable]
public class StatueAblities : HeadAbilityBase
{
    public static event Action<List<PlayerStatsType>, float> OnPassiveEffect;
    public static event Action OnPassiveRevoke;
    public static event Action<Enemy, float, Vector3, Transform> OnActiveHit;

    private event Action OnEnableHead;

    [Space(10)]
    [Header("Statue Head Properties")]
    [Header("Passive Ability")]
    [SerializeField] private List<PlayerStatsType> statsToEffect;
    [Header("Active Ability")]
    [SerializeField] private float throwBasePowerUpDirectionMultiplier = .5f;
    [SerializeField] private float thrownStayTime = 1.5f;
    [SerializeField] private float thrownReturnTime = 1.5f;
    [SerializeField] private float thrownReturnSpeed = 1.5f;

    private Rigidbody rb;
    private Collider col;
    private Vector3 _lookingInput = Vector3.zero;
    private bool drawAimAssist = false;
    private bool isThrown = false;
    private Coroutine returnCoroutine;
    private Transform playerTransform;

    private void OnEnable()
    {
        InputManager.OnLookInput += ChangeLookInput;
        OnEnableHead += StartTheStartFunction;
        OnEnableHead?.Invoke();
        OnEnableHead -= StartTheStartFunction;
    }

    private void OnDisable()
    {
        InputManager.OnLookInput -= ChangeLookInput;
    }

    private void StartTheStartFunction()
    {
        StartCoroutine(Start());
    }

    protected override IEnumerator Start()
    {
        StartCoroutine(base.Start());
        yield return new WaitForSeconds(PlayerDataManager.Instance.GetRecieverLoadDelay);
        OnPassiveRevoke?.Invoke(); // remove previous buffs before initilaizing head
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
            Vector3 dirToThrow = _lookingInput;
            dirToThrow.y = 0;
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
            Vector3 start = playerTransform.position;
            Vector3 dirToThrow = _lookingInput;
            dirToThrow.y = 0;
            Debug.DrawLine(start, start + _lookingInput, Color.white);
            // TODO: in the future we will have a pointer
        }
    }

    protected override void PassiveAbility(bool activatePassive)
    {
        // adds toughness
        if(activatePassive)
        {
            if(!playerTransform) playerTransform = transform.parent.parent;
            OnPassiveEffect?.Invoke(statsToEffect, passiveAbilityPower);
        }
        else
        {
            OnPassiveRevoke?.Invoke();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.collider.CompareTag("Enemy"))
        {
            // damage the enemy
            Vector3 impact = collision.collider.transform.position - collision.GetContact(0).point;
            OnActiveHit?.Invoke(collision.collider.GetComponent<Enemy>(), rb.velocity.magnitude, impact.normalized * 5, playerTransform);
        }
        else if (!collision.collider.CompareTag("Player")) // every thing else other than the player and enemies
        {
            // start return to player
            returnCoroutine ??= StartCoroutine(ReturnToPlayer());
        }
    }

    private IEnumerator ReturnToPlayer()
    {
        yield return new WaitForSeconds(thrownStayTime);
        rb.velocity = Physics.gravity * -0.75f;
        yield return new WaitForSeconds(thrownStayTime);
        rb.DOLookAt((playerTransform.position - transform.position).normalized, thrownStayTime);
        yield return new WaitForSeconds(thrownStayTime);
        float timer = 0;
        while(!Helpers.V3AlmostEqual(playerTransform.position, transform.position, 0.1f))
        {
            rb.velocity = (playerTransform.position - transform.position).normalized * thrownReturnSpeed;
            timer += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
            if(timer >= thrownReturnTime) break;
        }
        transform.SetParent(playerTransform, false);
        rb.isKinematic = true;
        col.isTrigger = true;
        transform.position = playerTransform.GetChild(2).position; // TODO: replace this with something that actually makes sense
        isThrown = false;
        returnCoroutine = null;
    }

}
