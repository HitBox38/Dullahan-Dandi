using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DialogUIManager : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private GameObject dialogUIParent;
    [SerializeField] private GameObject dialogHud;
    [SerializeField] private Transform dialogChoisesParent;
    [SerializeField] private GameObject dialogChoisePrefab;
    [SerializeField] private TextMeshProUGUI dialogNPCtext; 

    private Node _currentNode = null;

    private DialogNPC _currentNpc = null;

    private void OnEnable() 
    {
        PlayerDialog.OnPlayerNPCInteract += ToggleDialogUI;
        PlayerDialog.OnPlayerNearNPC += ToggleDialogHUD;
        DialogChoise.OnPlayerChooseAnswer += SendChoice;
    }

    private void  OnDisable()
    {
        PlayerDialog.OnPlayerNPCInteract -= ToggleDialogUI;
        PlayerDialog.OnPlayerNearNPC -= ToggleDialogHUD;
        DialogChoise.OnPlayerChooseAnswer -= SendChoice;
    }
    
    private void SendChoice(Choice choice)
    {
        if(_currentNpc != null)
        {
            _currentNpc.PlayerChoose(choice);
            RefreshUI();
        }
    }

    private void ToggleDialogUI(DialogNPC npc, bool activated)
    {
        if((dialogUIParent.activeInHierarchy && !activated) || npc == null)
        {
            dialogUIParent.SetActive(false);
            _currentNpc = null;
            _currentNode = null;
            return; 
        } 
        _currentNpc = npc;
        _currentNode = _currentNpc.GetCurrentNode();
        dialogUIParent.SetActive(true);
        RefreshUI();
    }
    private void ToggleDialogHUD(bool activated)
    {
        if(!dialogHud.activeInHierarchy && activated)
        {
            dialogHud.SetActive(true);
        }
        else if (dialogHud.activeInHierarchy && !activated)
        {
            dialogHud.SetActive(false);
            dialogUIParent.SetActive(false);
            _currentNpc = null;
            _currentNode = null;
        }
    }

    private void CreateChoicesButtons()
    {
        // clearing old choises will be moved to somewhere else
            for(int i = 0; i < dialogChoisesParent.childCount; i++) 
            {
                Destroy(dialogChoisesParent.GetChild(i).gameObject);
            }

            foreach(Choice choice in DialogNPC.GetChoices(_currentNode))
            {
                GameObject choiseButton = Instantiate(dialogChoisePrefab, dialogChoisesParent);
                choiseButton.GetComponent<DialogChoise>().SetChoice(choice);
            }
    }

    public void RefreshUI()
    {
        if(_currentNpc != null)
        {
            _currentNode = _currentNpc.GetCurrentNode();

            // update ui
            // to be changed with a regulator that makes dialog appear on the go like in all text games nowdays
            dialogNPCtext.text = DialogNPC.GetNodeContent(_currentNode);

            CreateChoicesButtons();
        } 
    }
}
