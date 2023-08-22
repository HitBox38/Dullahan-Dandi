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
    public int affectionToAdd;
    public int affectionRequired;
    public bool giveBlessing;
    public bool giveHead;
    public List<Choice> choices;
    public List<string> content;
}

[System.Serializable]
public class Choice
{
    public string text;
    public string destination;
}

public class DialogSystem : MonoBehaviour
{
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

    public static Node GetNextNode(Choice choice, DialogData currentDialog)
    {
        Node toReturn = null;
        foreach(Node node in currentDialog.nodes)
        {
            if(node.name == choice.destination)
            {
                toReturn = node;
            }
        }
        return toReturn;
    }
}
