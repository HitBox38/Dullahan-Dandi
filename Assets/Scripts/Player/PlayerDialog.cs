using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;
using AOT;

public class PlayerDialog : MonoBehaviour
{
    public static event Action<DialogNPC, bool> OnPlayerNPCInteract;

    private DialogNPC _currentNpc = null;

    private PlayerInteraction playerInteraction;

    // Start is called before the first frame update
    void Awake()
    {
        playerInteraction = GetComponent<PlayerInteraction>();
    }

    private void OnEnable()
    {
        playerInteraction.OnPlayerInteractWithNPC += PlayerInteractWithNPC;
    }

    private void OnDisable()
    {
        playerInteraction.OnPlayerInteractWithNPC -= PlayerInteractWithNPC;
    }

    private void PlayerInteractWithNPC(DialogNPC npc)
    {
        if(npc)
        {
            // if(_currentNpc)
            // {
            //     _currentNpc = null;
            //     OnPlayerNPCInteract?.Invoke(null, false);
            // }
            _currentNpc = npc;
            OnPlayerNPCInteract?.Invoke(npc, true);
        }
        else
        {
            _currentNpc = null;
            OnPlayerNPCInteract?.Invoke(null, false);
        }
    }
}
