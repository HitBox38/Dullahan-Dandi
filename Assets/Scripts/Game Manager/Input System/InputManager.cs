using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using System;
using Unity.VisualScripting;

public class InputManager : MonoBehaviour
{
    private InputSystemActions playerInput;
    private InputAction moveInputAction;
    private InputAction attackInputAction;
    private InputAction dashInputAction;
    private InputAction interactInputAction;
    private InputAction headUseInputAction;
    private InputAction lookingInputAction;
    private InputAction pauseGameInputAction;

    private Vector2 moveInput2 = Vector2.zero;
    private Vector3 moveInput3 = Vector3.zero;
    // private Vector2 mousePosition = Vector2.zero;
    private Vector2 lookStickInput = Vector2.zero;
    private Vector3 lookInput3 = Vector3.zero;
    // private bool IsPressReleased = false; // false = pressed button; true = released button

    public static event Action<Vector3> OnMovementInput;
    public static event Action OnDashInput;
    public static event Action OnInteractInput;
    public static event Action<bool> OnAttackInput;
    public static event Action<bool> OnHeadUseInput;
    public static event Action<Vector3> OnLookInput;
    public static event Action OnPauseGameInput;

    public static bool AnyKey;

    [SerializeField] private Vector3 aimRayOffset;

    private void Awake()
    {
        playerInput = new InputSystemActions();
        Cursor.lockState = CursorLockMode.Confined;
    }

    private void OnEnable()
    {
        moveInputAction = playerInput.Player.Move;
        attackInputAction = playerInput.Player.Fire;
        dashInputAction = playerInput.Player.Dash;
        interactInputAction = playerInput.Player.Interact;
        headUseInputAction = playerInput.Player.HeadUse;
        lookingInputAction = playerInput.Player.Looking;
        pauseGameInputAction = playerInput.Player.PauseGame;
        // enabling all of them
        moveInputAction.Enable();
        attackInputAction.Enable();
        dashInputAction.Enable();
        interactInputAction.Enable();
        headUseInputAction.Enable();
        lookingInputAction.Enable();
        pauseGameInputAction.Enable();

        StartCoroutine(LookInput());

        interactInputAction.performed += Interact;
        dashInputAction.performed += Dash;
        attackInputAction.performed += Attack;
        headUseInputAction.performed += HeadUse;
        pauseGameInputAction.performed += PauseGame;
    }

    private void OnDisable()
    {
        interactInputAction.performed -= Interact;
        dashInputAction.performed -= Dash;
        attackInputAction.performed -= Attack;
        headUseInputAction.performed -= HeadUse;
        pauseGameInputAction.performed -= PauseGame;

        // disable every inputAction
        moveInputAction.Disable();
        attackInputAction.Disable();
        dashInputAction.Disable();
        interactInputAction.Disable();
        headUseInputAction.Disable();
        lookingInputAction.Disable();
        pauseGameInputAction.Disable();
    }

    private void Update()
    {
        if(SceneController.GamePaused) return;
        if(moveInput2 != moveInputAction.ReadValue<Vector2>())
        {
            moveInput2 = moveInputAction.ReadValue<Vector2>();
            moveInput3 = new(moveInput2.x, 0, moveInput2.y);
            OnMovementInput?.Invoke(moveInput3);
        }
        lookStickInput = lookingInputAction.ReadValue<Vector2>();
        if(lookStickInput != Vector2.zero)
        {
            lookInput3 = new Vector3(lookStickInput.x, 0, lookStickInput.y);
            OnLookInput?.Invoke(lookInput3.ToIso());
        }
        AnyKey = Keyboard.current.anyKey.wasPressedThisFrame || Mouse.current.leftButton.wasPressedThisFrame;
    }

    private void Dash(InputAction.CallbackContext context)
    {
        if(SceneController.GameUI || SceneController.GamePaused) return;
        OnDashInput?.Invoke();
    }

    private void Interact(InputAction.CallbackContext context)
    {
        if(SceneController.GameUI || SceneController.GamePaused) return;
        OnInteractInput?.Invoke();
    }
    private void Attack(InputAction.CallbackContext context)
    {
        if(SceneController.GameUI || SceneController.GamePaused) return;
        OnAttackInput?.Invoke(attackInputAction.WasReleasedThisFrame());
    }

    private IEnumerator LookInput()
    {
        while(true)
        {
            if(SceneController.GameUI || SceneController.GamePaused)
            {
                yield return new WaitForEndOfFrame();
                continue;
            }
            Vector2 mousePos = Mouse.current.position.ReadValue();
            // if(mousePos == mousePosition) 
            // {
            //     yield return new WaitForEndOfFrame();
            //     continue;
            // }
            // mousePosition = mousePos;
            // Vector3 mouseWorldPosition = Vector3.zero; //= mainCam.ScreenToWorldPoint(new Vector3(mousePos.x, mousePos.y, mainCam.nearClipPlane));
            Ray ray = Camera.main.ScreenPointToRay(mousePos);

            Plane plane = new(Vector3.up, Vector3.zero);
            
            if (plane.Raycast(ray, out float distanceToPlane))
            {
                // hit.point is where the ray intersects a collider in the game world
                lookInput3 = ray.GetPoint(distanceToPlane);
            }
            // Debug.Log(lookInput3);
            // lookInput3 = new Vector3(mousePos.x / Screen.width - .5f, 0, mousePos.y / Screen.height - .5f);
            yield return new WaitForEndOfFrame();
            OnLookInput?.Invoke(lookInput3 + aimRayOffset);
        }
    }

    private void HeadUse(InputAction.CallbackContext context)
    {
        OnHeadUseInput?.Invoke(headUseInputAction.WasReleasedThisFrame());
    }

    private void PauseGame(InputAction.CallbackContext context)
    {
        OnPauseGameInput?.Invoke();
    }
}