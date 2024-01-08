using System;
using System.Collections;
using UnityEngine;
using DG.Tweening;
using TMPro;
using Unity.Mathematics;

public class PlayerAttack : MonoBehaviour
{
    [Header("Attack stats")]
    [SerializeField] int maxAttacksCombo = 3;
    [SerializeField] private float attackComboRecoverMinTime = .1f;
    [SerializeField] private float strongAttackPowerMultiplier = 1.5f;
    [SerializeField] private float strongAttackMinRequiredLoadTime = 2f;
    [SerializeField] private float strongAttackReloadCombatMinTime = .25f;
    [SerializeField, Range(1f, 4f)] private float attackSpeedDividerSubtracted = 2.5f;
    [SerializeField] private float attackSpeedFinalDivider = 4;
    [SerializeField] private Transform rotationFixTransform;
    
    [Header("Damage Indicator")]
    [SerializeField] private DamageIndicatorText indicatorPrefab;

    [Header("Temp attack stats")]
    [SerializeField] private CustomAttackCollider attackCollider;
    [SerializeField] private float maxAttackColliderRadius = 5;
    [SerializeField] private float minAttackColliderRadius = 5;
    [SerializeField] private Animator attackAnimator;

    private PlayerStatsManager statsManager;
    private float attackSpeed = 0; // -> nimbleness stat
    private float quickAttackPower = 0; // -> power stat
    private float strongAttackPower = 0; // -> power stat
    private float pushBackPower = 2;
    
    private int _maxAttacks = 0;
    private int _currentAttackCombo = 0;
    private float _attackComboRecoverTime = 0;
    private Coroutine attackComboStopCoroutine;

    private float _strongAttackReloadTime = 2;
    private bool _attackReloading = false;
    private float _strongAttackCounter = 0;
    private float _strongAttackRequiredLoadTime = 0;
    private Coroutine strongAttackCoroutine;

    private bool DidStrongAttack = false;
    private bool DidQuickAttack = false;

    private bool attackOnCursor = true;
    private Vector3 _lookingInput = Vector3.zero;
    private Vector3 _movingInput = Vector3.zero;

    public static event Action<Enemy, float, Vector3, Transform> OnEnemyHit;
    public static event Action<int> OnPlayerLightAttack;
    public static event Action OnPlayerHeavyAttack;
    public event Action OnPlayerAttack;
    public event Action<bool> OnAttackNeedColliderChange;

    [HideInInspector] public bool IsAttacking;

    public int GetCurrentComboNumber => _currentAttackCombo;
    public bool IsStrongAttack => DidStrongAttack;
    public float GetMaxColliderRadius => maxAttackColliderRadius;
    public float GetMinColliderRadius => minAttackColliderRadius;
    public float GetComboAttackRecoveryTime => _attackComboRecoverTime;

    private void Awake()
    {
        statsManager = GetComponent<PlayerStatsManager>();
        statsManager.OnPlayerStatChange += ChangeAttackStats;
        InputManager.OnAttackInput += StartAttack;
        InputManager.OnLookInput += ChangeLookInput;
        GameSettings.OnGameSettingsChange += SettingChanged;
        InputManager.OnMovementInput += ChangeMoveInput;
        attackCollider.OnCollision += AttackCollided;

        _maxAttacks = maxAttacksCombo;
    }

    private void OnDestroy()
    {
        statsManager.OnPlayerStatChange -= ChangeAttackStats;
        InputManager.OnAttackInput -= StartAttack;
        InputManager.OnLookInput -= ChangeLookInput;
        InputManager.OnMovementInput -= ChangeMoveInput;
        attackCollider.OnCollision -= AttackCollided;
        GameSettings.OnGameSettingsChange -= SettingChanged;
    }
    
    private void ChangeLookInput(Vector3 input)
    {
        if(!attackOnCursor) return;
        _lookingInput = input;
    }

    private void ChangeMoveInput(Vector3 input)
    {
        if(attackOnCursor) return;
        _movingInput = input;
    }

    private void SettingChanged(PlayerSettings settings)
    {
        attackOnCursor = settings.attackAtCursor;
    }
    
    private void ChangeAttackStats(PlayerStat stat)
    {
        if(stat.statType == PlayerStatsType.Power) 
        {
            quickAttackPower = stat.StatValue;
            strongAttackPower = stat.StatValue * strongAttackPowerMultiplier;
            pushBackPower = Mathf.Clamp(stat.StatValue, 2.5f, 10f);
        }
        else if(stat.statType == PlayerStatsType.Nimbleness)
        {
            attackSpeed = stat.StatValue / Mathf.Max(.1f, stat.StatValue - attackSpeedDividerSubtracted); // taking value returns speed which is 15 we need 0.15
            _strongAttackReloadTime = strongAttackReloadCombatMinTime - attackSpeed / attackSpeedFinalDivider;
            if(_strongAttackReloadTime < 0) _strongAttackReloadTime = 0;
            // diving it to be even less so that the recovery time will be in the matter of milliseconds
            _attackComboRecoverTime = attackComboRecoverMinTime - attackSpeed / attackSpeedFinalDivider;
            if(_attackComboRecoverTime < 0) _attackComboRecoverTime = 0;
            _strongAttackRequiredLoadTime = strongAttackMinRequiredLoadTime;// - attackSpeed / attackSpeedFinalDivider;
            if(_strongAttackRequiredLoadTime < 0) _strongAttackRequiredLoadTime = 0;
        }
    }

    private void StartAttack(bool isReleaseButton)
    {
        if(_currentAttackCombo < _maxAttacks && !_attackReloading && !SceneController.GameUI && !attackAnimator.gameObject.activeInHierarchy)
        {
            if(isReleaseButton)
            {
                IsAttacking = true;
                // change looking direction first
                Vector3 dir = transform.forward;
                if(!attackOnCursor)
                {
                    dir = _movingInput.ToIso();
                    if(dir.magnitude == 0) dir = transform.forward;
                }
                else
                {
                    dir = (_lookingInput - transform.position).normalized;
                    Debug.Log(dir);
                }
                dir.y = 0;
                StartCoroutine(RotatePlayerToAttack(dir));
                // then attack
                _currentAttackCombo++;
                if(attackComboStopCoroutine != null) StopCoroutine(attackComboStopCoroutine);
                attackComboStopCoroutine = StartCoroutine(StopAttackCombo());
                if(!DidStrongAttack)
                {
                    DidQuickAttack = true;
                    OnAttackNeedColliderChange?.Invoke(true);
                    if(strongAttackCoroutine != null) StopCoroutine(strongAttackCoroutine);
                    StartCoroutine(StartAnimation(_currentAttackCombo)); // animation
                    OnPlayerLightAttack?.Invoke(_currentAttackCombo);

                    OnPlayerAttack?.Invoke();
                }
                _strongAttackCounter = 0;
                StartCoroutine(DisableAttackCollider());
            }
            else
            {
                if(strongAttackCoroutine != null) StopCoroutine(strongAttackCoroutine);
                strongAttackCoroutine = StartCoroutine(StrongAttackCounter());
            }
        }
    }
    
    private IEnumerator RotatePlayerToAttack(Vector3 dir)
    {
        while(IsAttacking)
        {
            Quaternion rot = Quaternion.LookRotation(dir.normalized, Vector3.up);
            rotationFixTransform.DORotateQuaternion(rot, .005f);
            yield return new WaitForEndOfFrame();
        }
    }

    private void AttackCollided(Collider[] colliders)
    {
        foreach(Collider col in colliders)
        {
            if(col == null) continue;
            if(col.CompareTag("Enemy")) 
            {
                if(DidStrongAttack)
                {
                    Vector3 attackDir = (col.transform.position - transform.position).normalized;
                    attackDir.y = 0;
                    Attack(col.GetComponent<Enemy>(), strongAttackPower, attackDir * pushBackPower);
                    Instantiate(indicatorPrefab, col.transform.position + Vector3.up*1.5f, Quaternion.Euler(30, 45, 0)).SetNumber((int)strongAttackPower, attackDir);
                    // DidStrongAttack = false;
                }
                else if(DidQuickAttack)
                {
                    Vector3 attackDir = (col.transform.position - transform.position).normalized;
                    attackDir.y = 0;
                    Attack(col.GetComponent<Enemy>(), quickAttackPower, attackDir * pushBackPower);
                    Instantiate(indicatorPrefab, col.transform.position + Vector3.up*1.5f, Quaternion.Euler(30, 45, 0)).SetNumber((int)strongAttackPower, attackDir);
                    // DidQuickAttack = false;
                }
            }
        }
        DidStrongAttack = false;
        DidQuickAttack = false;
    }

    private void Attack(Enemy enemy, float damageToGive, Vector3 directionOfHit)
    {
        OnEnemyHit?.Invoke(enemy, damageToGive, directionOfHit, transform);
    }
    
    private IEnumerator DisableAttackCollider()
    {
        //yield return new WaitForSeconds(.15f);
        while (!AnimationHasFinished())
        {
            yield return new WaitForEndOfFrame();
        }
        attackAnimator.gameObject.SetActive(false);
    }

    private IEnumerator StrongAttackCounter()
    {
        while(_strongAttackCounter < _strongAttackRequiredLoadTime)
        {
            yield return new WaitForFixedUpdate();
            _strongAttackCounter += Time.fixedDeltaTime;
        }
        IsAttacking = true;
        DidStrongAttack = true;
        OnAttackNeedColliderChange?.Invoke(true);
        StartCoroutine(AttackReload());
        StartCoroutine(StartAnimation(3));
        _strongAttackCounter = 0;

        OnPlayerHeavyAttack?.Invoke();

        OnPlayerAttack?.Invoke();

        yield return StartCoroutine(DisableAttackCollider());
        IsAttacking = false;
        DidStrongAttack = false;
    }

    private IEnumerator StopAttackCombo()
    {
        yield return new WaitForSeconds(_attackComboRecoverTime);
        _currentAttackCombo = 0;
        OnAttackNeedColliderChange?.Invoke(false); // combo stops shrink to normal
        attackComboStopCoroutine = null;
        IsAttacking = false;
        attackAnimator.gameObject.SetActive(false);
        rotationFixTransform.DOLocalRotateQuaternion(Quaternion.identity, 0.15f);
    }

    private IEnumerator AttackReload()
    {
        _attackReloading = true;
        yield return new WaitForSeconds(_strongAttackReloadTime);
        _attackReloading = false;
    }

    private IEnumerator StartAnimation(int id)
    {
        attackAnimator.gameObject.SetActive(true);
        switch(id)
        {
            case 1:
                attackAnimator.Play("WhipAttack1", 0);
                break;
            case 2:
                attackAnimator.Play("WhipAttack2", 0);
                break;
            case 3:
                attackAnimator.Play("WhipAttack3", 0);
                break;
        }
        while(!AnimationHasFinished())
        {
            yield return new WaitForEndOfFrame();        
        }
    }

    private bool AnimationHasFinished()
    {
        return (attackAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1.0f) && (attackAnimator.GetCurrentAnimatorStateInfo(0).IsName("WhipAttack1") || attackAnimator.GetCurrentAnimatorStateInfo(0).IsName("WhipAttack2") || attackAnimator.GetCurrentAnimatorStateInfo(0).IsName("WhipAttack3"));
    }
}
