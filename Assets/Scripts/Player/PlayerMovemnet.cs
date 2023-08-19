using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovemnet : MonoBehaviour
{

    [SerializeField] private float turnSpeed = 360;

    [Header("Dashes")]
    [SerializeField] private float recoverFromDashTime = 0.2f;
    [SerializeField] private float dashMaxDistance = 5f;
    [SerializeField] private float dashForceMultiplier = 5f;
    [SerializeField] private int dashMaxAmount = 2;
    [SerializeField] private float dashReloadTime = 2;
    [SerializeField] private LayerMask dashBlockedLayers;

    private Rigidbody rb;
    private Collider col;
    private PlayerStatsManager statsManager;
    private Vector3 _movementInput = Vector3.zero;
    private int _dashAmount = 0;
    private bool isGrounded = true;
    private bool isDashing = false;
    private float speed = 5f;

    private void Awake()
    {
        statsManager = GetComponent<PlayerStatsManager>();
        statsManager.OnPlayerStatChange += ChanceSpeed;
        InputManager.OnMovementInput += ChangeMovementInput;
        InputManager.OnDashInput += DashInput;
    }

    private void OnDestroy()
    {
        statsManager.OnPlayerStatChange -= ChanceSpeed;
        InputManager.OnMovementInput -= ChangeMovementInput;
        InputManager.OnDashInput -= DashInput;
    }

    private void ChanceSpeed(PlayerStat stat)
    {
        if(stat.statType == PlayerStatsType.Nimbleness) speed = stat.statValue;
    }

    private void ChangeMovementInput(Vector3 input)
    {
        _movementInput = input;
    }

    private void DashInput()
    {
        if(_dashAmount > 0) 
        {
            _dashAmount--;
            StartCoroutine(Dash());
        }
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
            transform.rotation = Quaternion.RotateTowards(transform.rotation, rot, turnSpeed * Time.deltaTime);
            //rb.rotation = Quaternion.Lerp(transform.rotation, rot, turnSpeed * Time.deltaTime);
        }
        // check if there is a ground beneath
        if(!Physics.Raycast(transform.position, Vector3.down, 1.5f) && isGrounded)
        {
            isGrounded = false;
        }
        else if (Physics.Raycast(transform.position, Vector3.down, 1.5f) && !isGrounded)
        {
            isGrounded = true;
        }
    }

    private void FixedUpdate() 
    {
        //rb.MovePosition(transform.position + transform.forward * _input.normalized.magnitude * speed * Time.deltaTime);
        if(isGrounded && !isDashing) rb.velocity = _movementInput.normalized.magnitude * speed * transform.forward;
    }

    private IEnumerator Dash() 
    {
        isDashing = true;
        Vector3 dash = Vector3.zero;
        col.enabled = false;
        // making sure we dont go pass walls
        float dashDistance = dashMaxDistance;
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
        
        // TODO
        // dashing towards the mouse when no input from WASD
        rb.velocity = dash * dashForceMultiplier;
        yield return new WaitForSeconds(recoverFromDashTime);
        col.enabled = true;
        isDashing = false;
    }

    private IEnumerator DashTimed() 
    {
        yield return new WaitForSeconds(dashReloadTime);
        if(_dashAmount < dashMaxAmount) _dashAmount++;
        StartCoroutine(DashTimed());
    }
}
