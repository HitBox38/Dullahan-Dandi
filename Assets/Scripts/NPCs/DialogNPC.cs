using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class DialogNPC : MonoBehaviour
{
    [SerializeField] private DialogHolderDataSO dialogsDataHolder;

    [SerializeField] private string npcName;
    public int DialogIndex {get; private set;} = 0;
    public int AffectionForPlayer {get; private set;} = 0; // How much the NPC likes the player
    public string GetNpcName => npcName;
    public Node GetCurrentNode => _currentNode;
    public DialogData GetCurrentDialog => _currentDialog;

    private TextAsset _dialogJson;
    private DialogData _currentDialog;
    private Node _currentNode;
    private bool lastNode = false;

    private void Start() 
    {
        if(dialogsDataHolder.dialogsJsons.Length != 0) 
        {
            InitiateDialogData(0);
        }
        else 
        {
            Debug.LogError("Couldnt Load from jsons objects");
        }
    }

    private void InitiateDialogData(int index) 
    {
        _dialogJson = dialogsDataHolder.dialogsJsons[index];
        _currentDialog = GetDialogData(_dialogJson.text);
        _currentNode = DialogSystem.GetFirstNode(_currentDialog);
    }

    private DialogData GetDialogData(string json)
    {
        DialogData dialogData = JsonUtility.FromJson<DialogData>(json);
        return dialogData;
    }

    public void ApproachNpc() 
    {
        if(lastNode && DialogIndex < dialogsDataHolder.dialogsJsons.Length - 1) 
        {
            DialogIndex++;
            InitiateDialogData(DialogIndex);
        }
    }

    public void PlayerChoose(Choice playerChoice) 
    {
        foreach(Node node in _currentDialog.nodes) 
        {
            if(playerChoice.destination == node.name && AffectionForPlayer >= node.affectionRequired) 
            {
                //choice
                _currentNode = node;
                if(node.choices.Count <= 0)
                {
                    // Last Node in the dialog move to new dialog
                    lastNode = true;
                }
                else
                {
                    lastNode = false;
                }
                // Add affection based on the affectionToAdd value
                AffectionForPlayer += node.affectionToAdd;
                // And making sure it never goes below 0 so that it doesnt close all options that require 0 affection
                if(AffectionForPlayer < 0) AffectionForPlayer = 0;

                // if the next node has a buff attached then
                if(node.affectionRequired > 1) // maybe need anouther variable but it works for now
                {
                    // activate buff
                }
            }
        }
    }
}
