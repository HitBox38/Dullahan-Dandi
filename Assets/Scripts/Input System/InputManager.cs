using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class InputManager : MonoBehaviour
{
    private InputSystemActions playerInput;
    private InputAction moveInputAction;
    private InputAction attackInputAction;
    private InputAction dashInputAction;
    private InputAction interactInputAction;

    private Vector2 moveInput2 = Vector2.zero;
    private Vector3 moveInput3 = Vector3.zero;
    // public bool DashInput {get; private set;} = false;
    // public bool InteractInput {get; private set;} = false;

    public static event Action<Vector3> OnMovementInput;
    public static event Action OnDashInput;
    public static event Action OnInteractInput;

    private void Awake()
    {
        playerInput = new InputSystemActions();
    }

    private void OnEnable()
    {
        // 
        moveInputAction = playerInput.Player.Move;
        attackInputAction = playerInput.Player.Fire;
        dashInputAction = playerInput.Player.Dash;
        interactInputAction = playerInput.Player.Interact;
        // enabling all of them
        moveInputAction.Enable();
        attackInputAction.Enable();
        dashInputAction.Enable();
        interactInputAction.Enable();

        moveInputAction.performed += Move;
        interactInputAction.performed += Interact;
        dashInputAction.performed += Dash;
    }

    private void OnDisable()
    {
        moveInputAction.performed -= Move;
        interactInputAction.performed -= Interact;
        dashInputAction.performed -= Dash;
        // disable every inputAction
        moveInputAction.Disable();
        attackInputAction.Disable();
        dashInputAction.Disable();
        interactInputAction.Disable();
    }

    void Update()
    {
        // MovementInput = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical"));
        // DashInput = Input.GetButtonDown("Dash");
        // InteractInput = Input.GetButtonDown("Interact");
    }

    private void Move(InputAction.CallbackContext context)
    {
        moveInput2 = moveInputAction.ReadValue<Vector2>();
        moveInput3 = new(moveInput2.x, 0, moveInput2.y);
        OnMovementInput?.Invoke(moveInput3);
    }

    private void Dash(InputAction.CallbackContext context)
    {
        OnDashInput?.Invoke();
    }

    private void Interact(InputAction.CallbackContext context)
    {
        OnInteractInput?.Invoke();
    }
}
