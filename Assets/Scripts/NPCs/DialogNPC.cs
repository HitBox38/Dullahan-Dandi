using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class DialogData
{
    public string start;
    public string title;
    public List<Node> nodes;
}

[System.Serializable]
public class Node
{
    public string name;
    public List<Choice> choices;
    public List<string> content;
}

[System.Serializable]
public class Choice
{
    public string text;
    public string destination;
}

public class DialogNPC : MonoBehaviour
{
    /// <summary>
    /// for the DialogData class there is a Node array and foreach node you can get the choise
    /// the choise is an array of array the first [] is for the choise and the second [] is for
    /// either text [0] 
    /// or the targeted dialog [1]
    /// </summary>

    [SerializeField] private DialogHolderData dialogsDataHolder;

    public int DialogIndex {get; private set;} = 0;

    private TextAsset _dialogJson;

    private DialogData _currentDialog;

    private Node _currentNode;

    private int _currentNodeIndex;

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
        _currentNode = GetFirstNode(_currentDialog);
    }

    private DialogData GetDialogData(string json)
    {
        DialogData dialogData = JsonUtility.FromJson<DialogData>(json);
        return dialogData;
    }

    public Node GetCurrentNode() 
    {
        if(_currentDialog == null && DialogIndex < dialogsDataHolder.dialogsJsons.Length) 
        {
            DialogIndex++;
            InitiateDialogData(DialogIndex);
        }
        return _currentNode;
    }

    public void PlayerChoose(Choice playerChoice) 
    {
        foreach(Node node in _currentDialog.nodes) 
        {
            if(playerChoice.destination == node.name) 
            {
                //choice
                _currentNode = node;
            }
        }
    }

    public static Node GetFirstNode(DialogData data) 
    {
        Node nodeToReturn = null;
        foreach(Node n in data.nodes)
        {
            if(n.name == data.start) 
            {
                nodeToReturn = n;
                break;
            }
        }
        return nodeToReturn;
    }

    public static List<Choice> GetChoices(Node currentNode) 
    {
        List<Choice> temp = new();
        foreach(Choice choice in currentNode.choices) 
        {
            temp.Add(choice);
        }
        return temp;
    }

    public static string GetNodeContent(Node currentNode) 
    {
        string toReturn = null;
        foreach(string str in currentNode.content) 
        {
            if(toReturn == null) 
            {
                toReturn = str;
            }
            else 
            {
                toReturn += '\n' + str;
            }
        }
        return toReturn;
    }
}
