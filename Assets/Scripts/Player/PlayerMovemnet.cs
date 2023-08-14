using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovemnet : MonoBehaviour
{

    [SerializeField] private float speed = 5f;
    [SerializeField] private float turnSpeed = 360;

    [Header("Dashes")]
    [SerializeField] private float dashMaxDistance = 5f;
    [SerializeField] private int dashMaxAmount = 2;
    [SerializeField] private float dashReloadTime = 2;
    [SerializeField] private LayerMask dashBlockedLayers;

    private Rigidbody rb;
    private InputManager inputManager;

    private Vector3 _movementInput = Vector3.zero;

    private int _dashAmount = 0;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        inputManager = FindObjectOfType<InputManager>();
        _dashAmount = dashMaxAmount;
        StartCoroutine(DashTimed());
    }

    // Update is called once per frame
    void Update()
    {
        _movementInput = inputManager.MovementInput;

        if(inputManager.DashInput && _dashAmount > 0) 
        {
            _dashAmount--;
            Dash();
        }
        //
        // looking
        //
        if(_movementInput != Vector3.zero) 
        {
            Quaternion rot = Quaternion.LookRotation(_movementInput.ToIso(), Vector3.up); // ToIso is a function i made in Helpers
            transform.rotation = Quaternion.RotateTowards(transform.rotation, rot, turnSpeed * Time.deltaTime);
            //rb.rotation = Quaternion.Lerp(transform.rotation, rot, turnSpeed * Time.deltaTime);
        }
    }

    private void FixedUpdate() 
    {
        //rb.MovePosition(transform.position + transform.forward * _input.normalized.magnitude * speed * Time.deltaTime);
        rb.velocity = _movementInput.normalized.magnitude * speed * transform.forward;
    }

    private void Dash() 
    {
        Vector3 dash = transform.position;

        // making sure we dont go pass walls
        float dashDistance = dashMaxDistance;
        if(Physics.Raycast(transform.position, _movementInput.ToIso(), out RaycastHit hit, dashMaxDistance  + 1, dashBlockedLayers)) 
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
        
        rb.MovePosition(dash);
        rb.velocity = Vector3.zero;
    }

    private IEnumerator DashTimed() 
    {
        yield return new WaitForSeconds(dashReloadTime);
        if(_dashAmount < dashMaxAmount) _dashAmount++;
        StartCoroutine(DashTimed());
    }
}
