using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovemnet : MonoBehaviour
{

    [SerializeField] private float speed = 5f;
    [SerializeField] private float turnSpeed = 360;
    private Rigidbody rb;
    private InputManager inputManager;
    private Vector3 _input;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        inputManager = FindObjectOfType<InputManager>();
    }

    // Update is called once per frame
    void Update()
    {
        _input = inputManager.MovementInput;
        //
        // looking
        //
        if(_input != Vector3.zero) 
        {
            Quaternion rot = Quaternion.LookRotation(_input.ToIso(), Vector3.up); // ToIso is a function i made in Utils
            transform.rotation = Quaternion.RotateTowards(transform.rotation, rot, turnSpeed * Time.deltaTime);
            //rb.rotation = Quaternion.Lerp(transform.rotation, rot, turnSpeed * Time.deltaTime);
        }
    }

    private void FixedUpdate() 
    {
        //rb.MovePosition(transform.position + transform.forward * _input.normalized.magnitude * speed * Time.deltaTime);
        rb.velocity = _input.normalized.magnitude * speed * transform.forward;
    }
}
