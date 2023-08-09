using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDialog : MonoBehaviour
{
    [Header("Dialog Detector")]
    [SerializeField] private float dialogDetectorRadius = 2.5f;
    [SerializeField] private LayerMask dialogLayer;

    [Header("UI Elements")]
    [SerializeField] private GameObject DialogUIParent;
    [SerializeField] private GameObject DialogHud;

    private Node _currentNode = null;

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
        if(Physics.SphereCast(transform.position, dialogDetectorRadius, Vector3.zero ,out RaycastHit hitInfo, 5, dialogLayer)) {
            
            DialogHud.SetActive(true);

            if(inputManager.InteractInput && !DialogUIParent.activeInHierarchy) 
            {
                // start the conversation
                DialogHud.SetActive(false);
                DialogUIParent.SetActive(true);
                _currentNpc = hitInfo.transform.GetComponent<DialogNPC>();
                _currentNode = _currentNpc.GetCurrentNode();
            }
        }
        else 
        {
            DialogHud.SetActive(false);
            DialogUIParent.SetActive(false);
            _currentNpc = null;
            _currentNode = null;
        }

        if(_currentNode != null) 
        {
            // update ui
        }
    }
}
