using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class PlayerInteraction : MonoBehaviour
{
    public event Action<DialogNPC> OnPlayerInteractWithNPC;

    public static event Action<bool> OnPlayerInteractWithBountyBoard;
    public static event Action<bool> OnPlayerInteractWithHeadStorage;
    public static event Action<bool> OnPlayerNearInteraction;

    [Header("Interaction Detector")]
    [SerializeField] private float interactionDetectorRadius = 2.5f;
    [SerializeField] private LayerMask interactionNpcLayer;

    //private InputManager inputManager;
    private bool NearInteraction = false;
    private Collider[] interactScanner;

    // Start is called before the first frame update
    void Start()
    {
        // inputManager = FindObjectOfType<InputManager>();
    }

    private void Awake()
    {
        InputManager.OnInteractInput += InteractInput;
    }

    private void OnDestroy()
    {
        InputManager.OnInteractInput -= InteractInput;
    }

    private void InteractInput()
    {
        if (NearInteraction) 
            {
                if (interactScanner[0].gameObject.TryGetComponent<DialogNPC>(out DialogNPC npc))
                {
                    OnPlayerInteractWithNPC?.Invoke(npc);
                    OnPlayerNearInteraction?.Invoke(false);
                }
                else if (interactScanner[0].gameObject.TryGetComponent<BountyBoard>(out _))
                {
                    OnPlayerInteractWithBountyBoard?.Invoke(true);
                    OnPlayerNearInteraction?.Invoke(false);
                }
                else if (interactScanner[0].gameObject.TryGetComponent<HeadStorage>(out _))
                {
                    OnPlayerInteractWithHeadStorage?.Invoke(true);
                    OnPlayerNearInteraction?.Invoke(false);
                }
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
                OnPlayerNearInteraction?.Invoke(NearInteraction);
            }
        }
        else 
        {
            if (NearInteraction)
            {
                NearInteraction = false;
                OnPlayerNearInteraction?.Invoke(NearInteraction);
                OnPlayerInteractWithNPC?.Invoke(null);
                OnPlayerInteractWithBountyBoard?.Invoke(false);
                OnPlayerInteractWithHeadStorage?.Invoke(false);
            }
        }
    }
}
