using System.Collections;
using UnityEngine;
using DG.Tweening;
using System;

public class PlayerMovement : MonoBehaviour
{

    //public event Action<float, Vector3> OnPlayerFallOutOfMap;

    public static event Action<float> OnPlayerDash;

    // [SerializeField] private float turnSpeed = 2600;
    [SerializeField] private float turnDuration = .05f;
    [SerializeField] private float attackMoveSpeedDivider = 2.5f;

    [Header("Dashes")]
    [SerializeField] private float recoverFromDashTime = 0.2f;
    [SerializeField] private float dashMaxDistance = 5f;
    [SerializeField] private float dashForceMultiplier = 5f;
    [SerializeField] private int dashMaxAmount = 2;
    [SerializeField] private float dashReloadTime = 2;
    // [SerializeField] private float attackWalkRecoveryTime = 0.33f;
    [SerializeField] private LayerMask dashBlockedLayers;
    /*
    [Header("Ground Detection")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float minYFallingOutOfMap = -25;
    [SerializeField] private float fallingOutOfMapDamage = 25;
    */
    private Rigidbody rb;
    private Collider col;
    private PlayerStatsManager statsManager;
    private PlayerAttack pAttack;
    private Vector3 _movementInput = Vector3.zero;
    private Vector3 _lookingInput = Vector3.zero;
    private int _dashAmount = 0;
    // private bool isGrounded = false;
    private bool isAttacking = false;
    public bool IsDashing {get; private set;} = false;
    private float speed = 5f;
    private bool dashAtCursor = false;
    // private Vector3 positionBeforeFall = Vector3.zero;

    private Coroutine isAttackingCoroutine;

    private void Awake()
    {
        pAttack = GetComponent<PlayerAttack>();
        statsManager = GetComponent<PlayerStatsManager>();
        pAttack.OnPlayerAttack += AttackStopMovement;
        statsManager.OnPlayerStatChange += ChangeSpeed;
        InputManager.OnMovementInput += ChangeMovementInput;
        InputManager.OnLookInput += ChangeLookInput;
        InputManager.OnDashInput += DashInput;
        GameSettings.OnGameSettingsChange += SettingChanged;
    }

    private void OnDestroy()
    {
        statsManager.OnPlayerStatChange -= ChangeSpeed;
        pAttack.OnPlayerAttack -= AttackStopMovement;
        InputManager.OnMovementInput -= ChangeMovementInput;
        InputManager.OnLookInput -= ChangeLookInput;
        InputManager.OnDashInput -= DashInput;
        GameSettings.OnGameSettingsChange -= SettingChanged;
    }

    private void SettingChanged(PlayerSettings settings)
    {
        dashAtCursor = settings.dashAtCursor;
    }

    private void ChangeSpeed(PlayerStat stat)
    {
        if(stat.statType == PlayerStatsType.Nimbleness) speed = stat.StatValue;
    }

    private void ChangeMovementInput(Vector3 input)
    {
        _movementInput = input;
    }

    private void ChangeLookInput(Vector3 input)
    {
        _lookingInput = input;
    }

    private void DashInput()
    {
        if(_dashAmount > 0) 
        {
            _dashAmount--;
            StartCoroutine(Dash());
        }
    }

    private void AttackStopMovement()
    {
        if(isAttackingCoroutine == null)
        {
            isAttackingCoroutine = StartCoroutine(WaitForRecovery());
        }
        else
        {
            StopCoroutine(isAttackingCoroutine);
            isAttackingCoroutine = StartCoroutine(WaitForRecovery());
        }
    }

    private IEnumerator WaitForRecovery()
    {
        isAttacking = true;
        //yield return new WaitForSeconds(attackWalkRecoveryTime);
        yield return new WaitForSeconds(pAttack.GetComboAttackRecoveryTime);
        isAttacking = false;
    }

    // Start is called before the first frame update
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
        _dashAmount = dashMaxAmount;
        StartCoroutine(DashTimed());
    }

    // Update is called once per frame
    private void Update()
    {
        // if(speed != statsManager.AllPlayerStats[1].statValue) speed = statsManager.AllPlayerStats[1].statValue;
        //
        // looking
        //
        if(_movementInput != Vector3.zero)
        {
            Quaternion rot = Quaternion.LookRotation(_movementInput.ToIso(), Vector3.up); // ToIso is a function i made in Helpers
            transform.DORotateQuaternion(rot, turnDuration);
        }
        // check if there is a ground beneath
        // if(!Physics.Raycast(transform.position, Vector3.down, col.bounds.extents.y  * 1.1f, groundLayer) && isGrounded)
        // {
        // isGrounded = false;
        // }
        // if (Physics.Raycast(transform.position, Vector3.down, col.bounds.extents.y * 1.1f, groundLayer) && !isGrounded)
        // {
        //     isGrounded = true;
        // }

        // if(!isGrounded)
        // {
        //     if(transform.position.y < minYFallingOutOfMap)
        //     {
        //         transform.position = positionBeforeFall;
        //         OnPlayerFallOutOfMap?.Invoke(fallingOutOfMapDamage, Vector3.up * 10);
        //     }
        // }
        // else
        // {
        //     positionBeforeFall = transform.position;
        // }
    }

    private void FixedUpdate() 
    {
        if(!IsDashing)
        {
            if(!isAttacking) rb.velocity = _movementInput.normalized.magnitude * speed * transform.forward;// + Physics.gravity;
            else rb.velocity = _movementInput.normalized.magnitude * speed * transform.forward / attackMoveSpeedDivider;
            if(_movementInput.magnitude == 0) rb.velocity = Vector3.zero;
        }
        //rb.MovePosition(transform.position + transform.forward * _input.normalized.magnitude * speed * Time.deltaTime);
    }

    private IEnumerator Dash() 
    {
        IsDashing = true;
        Vector3 dash = Vector3.zero;
        col.enabled = false;
        float dashDistance = dashMaxDistance;
        if(dashAtCursor)
        {
            Vector3 dir = (_lookingInput - transform.position).normalized;// _lookingInput;
            dir.y = 0;
            // making sure we dont go pass walls
            if(Physics.Raycast(transform.position, dir, out RaycastHit hit, dashMaxDistance, dashBlockedLayers))
            {
                dashDistance = hit.distance - 1;
            }
            dash = dir.normalized * dashDistance;
        }
        else
        {
            if(_movementInput.magnitude != 0)
            {
                // making sure we dont go pass walls
                if(Physics.Raycast(transform.position, _movementInput.ToIso(), out RaycastHit hit, dashMaxDistance, dashBlockedLayers)) 
                {
                    dashDistance = hit.distance - 1;
                }
                // adding to position based on movement * dash multiplier
                if(_movementInput.z != 0)
                {
                    dash += _movementInput.z * dashDistance * Vector3.forward.ToIso();
                }
                if(_movementInput.x != 0)
                {
                    dash += _movementInput.x * dashDistance * Vector3.right.ToIso();
                }
            }
            else
            {
                Vector3 dir = transform.forward;
                dir.y = 0;
                // making sure we dont go pass walls
                if(Physics.Raycast(transform.position, dir, out RaycastHit hit, dashMaxDistance, dashBlockedLayers))
                {
                    dashDistance = hit.distance - 1;
                }
                
                dash = dir.normalized * dashDistance;
            }
        }
        dash.y = 0; // making sure we dont jump with it
        if(!isAttacking)
        {
            // rotating towards the dash
            Quaternion rot = Quaternion.LookRotation(dash, Vector3.up);
            transform.DORotateQuaternion(rot, .005f);
        }
        rb.velocity = dash * dashForceMultiplier;
        OnPlayerDash.Invoke(recoverFromDashTime);
        yield return new WaitForSeconds(recoverFromDashTime);
        col.enabled = true;
        IsDashing = false;
    }

    private IEnumerator DashTimed() 
    {
        yield return new WaitForSeconds(dashReloadTime);
        if(_dashAmount < dashMaxAmount) _dashAmount++;
        StartCoroutine(DashTimed());
    }
}
