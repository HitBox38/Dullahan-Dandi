using System.Collections.Generic;
using UnityEngine;
using System;
using System.Linq;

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
    public Metadata metadata;
}

[System.Serializable]
public class Choice
{
    public string text;
    public string destination;
}

[System.Serializable]
public class Metadata
{
    public int affectionToAdd;
    public int affectionRequired;
    public bool giveBlessing;
    public bool giveHead;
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
        if(currentNode == null) return temp; // if we dont have any choices left then just dont generate
        foreach(Choice choice in currentNode.choices) 
        {
            temp.Add(choice);
        }
        return temp;
    }

    public static string[] GetNodeContent(Node currentNode) 
    {
        return currentNode.content.ToArray();
        // List<string> currentContent = currentNode.content;
        // string stringToCut = "";
        // foreach(string str in currentContent)
        // {
        //     stringToCut += '\n' + str;
        // }
        // // List<string> linesWithDupes = SplitIntoChunks(stringToCut, 3); // Your method to get the lines
        // // HashSet<string> seenLines = new();
        // // List<string> linesNoDupes = linesWithDupes.Where(x => seenLines.Add(x)).ToList();
        // // return linesNoDupes.ToArray();
        // return SplitIntoChunks(Helpers.RemoveEmptyLines(stringToCut), 3).ToArray();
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

    // private static List<string> SplitIntoChunks(string input, int chunkSize)
    // {
    //     // Split the input into lines
    //     string[] lines = input.Split(new[] { '\n' }, StringSplitOptions.None);

    //     // Prepare a list to hold the chunks
    //     List<string> chunks = new();

    //     // Iterate over the lines and group them into chunks
    //     for (int i = 0; i < lines.Length; i += chunkSize)
    //     {
    //         // Get the current chunk
    //         string chunk = string.Join( '\n' , lines.Skip(i).Take(chunkSize));

    //         // Add the chunk to the list
    //         chunks.Add(chunk);
    //     }

    //     return chunks;
    // }
}
