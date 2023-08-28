using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using System;
using UnityEditor.SearchService;

public class InputManager : MonoBehaviour
{
    private InputSystemActions playerInput;
    private InputAction moveInputAction;
    private InputAction attackInputAction;
    private InputAction dashInputAction;
    private InputAction interactInputAction;
    private InputAction headUseInputAction;
    // private InputAction lookingInputAction;

    private Vector2 moveInput2 = Vector2.zero;
    private Vector3 moveInput3 = Vector3.zero;
    // private Vector2 lookInput2 = Vector2.zero;
    private Vector3 lookInput3 = Vector3.zero;
    // private bool IsPressReleased = false; // false = pressed button; true = released button

    public static event Action<Vector3> OnMovementInput;
    public static event Action OnDashInput;
    public static event Action OnInteractInput;
    public static event Action<bool> OnAttackInput;
    public static event Action<bool> OnHeadUseInput;
    public static event Action<Vector3> OnLookInput;

    public static bool AnyKey;

    private void Awake()
    {
        playerInput = new InputSystemActions();
    }

    private void OnEnable()
    {
        moveInputAction = playerInput.Player.Move;
        attackInputAction = playerInput.Player.Fire;
        dashInputAction = playerInput.Player.Dash;
        interactInputAction = playerInput.Player.Interact;
        headUseInputAction = playerInput.Player.HeadUse;
        // lookingInputAction = playerInput.Player.Looking;
        // enabling all of them
        moveInputAction.Enable();
        attackInputAction.Enable();
        dashInputAction.Enable();
        interactInputAction.Enable();
        headUseInputAction.Enable();
        // lookingInputAction.Enable();

        StartCoroutine(LookInput());

        interactInputAction.performed += Interact;
        dashInputAction.performed += Dash;
        attackInputAction.performed += Attack;
        headUseInputAction.performed += HeadUse;
    }

    private void OnDisable()
    {
        interactInputAction.performed -= Interact;
        dashInputAction.performed -= Dash;
        attackInputAction.performed -= Attack;
        headUseInputAction.performed -= HeadUse;

        // disable every inputAction
        moveInputAction.Disable();
        attackInputAction.Disable();
        dashInputAction.Disable();
        interactInputAction.Disable();
        headUseInputAction.Disable();
        // lookingInputAction.Disable();
    }

    private void Update()
    {
        if(moveInput2 != moveInputAction.ReadValue<Vector2>())
        {
            moveInput2 = moveInputAction.ReadValue<Vector2>();
            moveInput3 = new(moveInput2.x, 0, moveInput2.y);
            OnMovementInput?.Invoke(moveInput3);
        }
        AnyKey = Keyboard.current.anyKey.wasPressedThisFrame;
    }

    private void Dash(InputAction.CallbackContext context)
    {
        if(SceneController.GameUI) return;
        OnDashInput?.Invoke();
    }

    private void Interact(InputAction.CallbackContext context)
    {
        if(SceneController.GameUI) return;
        OnInteractInput?.Invoke();
    }
    private void Attack(InputAction.CallbackContext context)
    {
        if(SceneController.GameUI) return;
        OnAttackInput?.Invoke(attackInputAction.WasReleasedThisFrame());
    }

    private IEnumerator LookInput()
    {
        while(true)
        {
            // lookInput2 = lookingInputAction.ReadValue<Vector2>();
            // lookInput3 = new(lookInput2.x, lookInput2.y, Camera.main.nearClipPlane);
            // if(!(lookInput2.x <= 1 && lookInput2.y <= 1 && lookInput2.x >= -1 && lookInput2.y >= -1))
            // {
            //     Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
            //     if (Physics.Raycast(ray, out RaycastHit hitInfo, 100))
            //     {
            //         lookInput3 = hitInfo.point;
            //         Debug.DrawRay(ray.origin, hitInfo.normal, Color.red);
            //     }
            // }
            // else // TODO add controller friendly
            // {
            //     lookInput3 = 
            // }
            Vector2 mousePos = Mouse.current.position.ReadValue();
            lookInput3 = new Vector3(mousePos.x / Screen.width - .5f, 0, mousePos.y / Screen.height - .5f);
            yield return new WaitForSeconds(0.05f);
            OnLookInput?.Invoke(lookInput3.ToIso());
        }
    }

    private void HeadUse(InputAction.CallbackContext context)
    {
        OnHeadUseInput?.Invoke(headUseInputAction.WasReleasedThisFrame());
    }
}