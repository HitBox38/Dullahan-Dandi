using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class DialogNPC : MonoBehaviour
{
    [SerializeField] private DialogHolderData dialogsDataHolder;

    [SerializeField] private string npcName;
    public int DialogIndex {get; private set;} = 0;
    public string GetNpcName => npcName;
    public Node GetCurrentNode => _currentNode;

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
            if(playerChoice.destination == node.name) 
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
            }
        }
    }
}
