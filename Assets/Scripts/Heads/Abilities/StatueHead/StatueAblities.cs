using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[System.Serializable]
public class StatueAblities : HeadAbilityBase
{
    public static event Action<List<PlayerStatsType>, float> OnPassiveEffect;
    public static event Action OnPassiveRevoke;

    [Space(10)]
    [Header("Statue Head Properties")]
    [Header("Passive Ability")]
    [SerializeField] private List<PlayerStatsType> statsToEffect;
    [Header("Active Ability")]
    [SerializeField] private float throwBasePowerUpDirectionMultiplier = .5f;

    private Rigidbody rb;
    private Vector3 _lookingInput = Vector3.zero;

    private void OnEnable()
    {
        InputManager.OnLookInput += ChangeLookInput;
    }

    private void OnDisable()
    {
        InputManager.OnLookInput -= ChangeLookInput;
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void ChangeLookInput(Vector3 input)
    {
        _lookingInput = input;
    }

    protected override void ActiveAbility(bool releasedButton)
    {
        // throw mechanic   
        if(releasedButton)
        {
            transform.SetParent(null);
            rb.isKinematic = false;
            Vector3 dirToThrow = _lookingInput;
            dirToThrow.y = 0;
            rb.velocity = dirToThrow * activeAbilityPower + Vector3.up * throwBasePowerUpDirectionMultiplier;
        }
        else 
        {
            // aiming the head
        }
    }

    protected override void PassiveAbility(bool activatePassive)
    {
        // adds toughness
        if(activatePassive)
        {
            OnPassiveEffect?.Invoke(statsToEffect, passiveAbilityPower);
        }
        else
        {
            OnPassiveRevoke?.Invoke();
        }
    }

}
