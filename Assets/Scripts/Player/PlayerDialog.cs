using UnityEngine;
using System;

public class PlayerDialog : MonoBehaviour
{
    public static event Action<DialogNPC, bool> OnPlayerNPCInteract;

    private DialogNPC _currentNpc = null;

    private PlayerInteraction playerInteraction;

    private Data_Manager _dataManager; // Kirill's Data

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
            _dataManager.DataOfInteractionsNPC(_currentNpc); // Kirill's Data
            OnPlayerNPCInteract?.Invoke(npc, true);
        }
        else
        {
            _currentNpc = null;
            OnPlayerNPCInteract?.Invoke(null, false);
        }
    }
}
