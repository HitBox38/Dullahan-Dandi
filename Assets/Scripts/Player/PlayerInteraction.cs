using UnityEngine;
using System;

public class PlayerInteraction : MonoBehaviour
{
    public event Action<DialogNPC> OnPlayerInteractWithNPC;

    public static event Action<bool> OnPlayerInteractWithBountyBoard;
    public static event Action<bool> OnPlayerInteractWithHeadStorage;
    public static event Action<bool> OnPlayerInteractWithRoomReward;
    public static event Action OnPlayerInteractWithPortal;


    [Header("Interaction Detector")]
    [SerializeField] private float interactionDetectorRadius = 2.5f;
    [SerializeField] private LayerMask interactionNpcLayer;
    [SerializeField] private GameObject interactionHud;

    //private InputManager inputManager;
    private bool NearInteraction = false;
    private Collider[] interactScanner;

    private void Awake()
    {
        InputManager.OnInteractInput += InteractInput;
        InputManager.OnPauseGameInput += ExitAllMenus;
    }

    private void OnDestroy()
    {
        InputManager.OnInteractInput -= InteractInput;
        InputManager.OnPauseGameInput -= ExitAllMenus;
    }

    private void InteractInput()
    {
        if (NearInteraction) 
            {
                SceneController.GameUI = true;
                if (interactScanner[0].gameObject.TryGetComponent<DialogNPC>(out DialogNPC npc))
                {
                    OnPlayerInteractWithNPC?.Invoke(npc);
                    // OnPlayerNearInteraction?.Invoke(false);
                    ToggleDialogHUD(false);
                }
                else if (interactScanner[0].gameObject.TryGetComponent<BountyBoard>(out _))
                {
                    OnPlayerInteractWithBountyBoard?.Invoke(true);
                    // OnPlayerNearInteraction?.Invoke(false);
                    ToggleDialogHUD(false);
                }
                else if (interactScanner[0].gameObject.TryGetComponent<HeadStorage>(out _))
                {
                    OnPlayerInteractWithHeadStorage?.Invoke(true);
                    // OnPlayerNearInteraction?.Invoke(false);
                    ToggleDialogHUD(false);
                }
                else if (interactScanner[0].gameObject.TryGetComponent<Reward>(out _))
                {
                    OnPlayerInteractWithRoomReward?.Invoke(true);
                    ToggleDialogHUD(false);
                }
                else if (interactScanner[0].gameObject.TryGetComponent<RunesPortal>(out _))
                {
                    OnPlayerInteractWithPortal?.Invoke();
                    ToggleDialogHUD(false);
                }
            }
    }

    private void ToggleDialogHUD(bool activated)
    {
        if(!interactionHud.activeInHierarchy && activated)
        {
            interactionHud.SetActive(true);
        }
        else if (interactionHud.activeInHierarchy && !activated)
        {
            interactionHud.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        interactScanner = Physics.OverlapSphere(transform.position, interactionDetectorRadius, interactionNpcLayer);
        if (interactScanner.Length > 0) 
        {
            if(!NearInteraction)
            {
                NearInteraction = true;
                // OnPlayerNearInteraction?.Invoke(NearInteraction);
                ToggleDialogHUD(NearInteraction);
            }
        }
        else 
        {
            if (NearInteraction)
            {
                NearInteraction = false;
                // OnPlayerNearInteraction?.Invoke(NearInteraction);
                ToggleDialogHUD(false);
                OnPlayerInteractWithNPC?.Invoke(null);
                OnPlayerInteractWithBountyBoard?.Invoke(false);
                OnPlayerInteractWithHeadStorage?.Invoke(false);
                OnPlayerInteractWithRoomReward?.Invoke(false);
                SceneController.GameUI = false;
            }
        }
    }

    private void ExitAllMenus()
    {
        if(NearInteraction)
        {
            NearInteraction = false;
            // OnPlayerNearInteraction?.Invoke(NearInteraction);
            ToggleDialogHUD(false);
            OnPlayerInteractWithNPC?.Invoke(null);
            OnPlayerInteractWithBountyBoard?.Invoke(false);
            OnPlayerInteractWithHeadStorage?.Invoke(false);
            OnPlayerInteractWithRoomReward?.Invoke(false);
            SceneController.GameUI = false;
        }
    }
}
