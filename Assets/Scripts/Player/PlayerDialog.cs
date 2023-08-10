using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

public class PlayerDialog : MonoBehaviour
{
    public static event Action<DialogNPC, bool> OnPlayerNPCInteract;
    public static event Action<bool> OnPlayerNearNPC;

    [Header("Dialog Detector")]
    [SerializeField] private float dialogDetectorRadius = 2.5f;
    [SerializeField] private LayerMask dialogNpcLayer;

    private DialogNPC _currentNpc = null;

    private InputManager inputManager;

    // Start is called before the first frame update
    void Start()
    {
        inputManager = FindObjectOfType<InputManager>();
    }

    // Update is called once per frame
    void Update()
    {
        Collider[] npcScanner = Physics.OverlapSphere(transform.position, dialogDetectorRadius, dialogNpcLayer);
        if(npcScanner.Length > 0) {
            
            OnPlayerNearNPC?.Invoke(true);

            if(inputManager.InteractInput && _currentNpc == null) 
            {
                // start the conversation
                _currentNpc = npcScanner[0].transform.GetComponent<DialogNPC>();
                OnPlayerNPCInteract?.Invoke(_currentNpc, true);
            }
        }
        else 
        {
            _currentNpc = null;
            OnPlayerNearNPC?.Invoke(false);
            OnPlayerNPCInteract?.Invoke(null, false);
        }
    }
}
