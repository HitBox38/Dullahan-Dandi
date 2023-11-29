using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class BinarySpacePatitioner
{
    private BspRoomNode rootNode;
    public BspRoomNode GetRootNode => rootNode;

    public BinarySpacePatitioner(int dungeonWidth, int dungeonLength)
    {
        rootNode = new BspRoomNode(new Vector2Int(0, 0), new Vector2Int(dungeonWidth, dungeonLength), null, 0);
    }

    internal List<BspRoomNode> PrepareNodeCollection(int maxIterations, int minRoomWidth, int minRoomLength)
    {
        Queue<BspRoomNode> graph = new();
        List<BspRoomNode> listToReturn = new();
        graph.Enqueue(rootNode);
        listToReturn.Add(rootNode);
        for(int i = 0; i < maxIterations; i++)
        {
            BspRoomNode currentNode = graph.Dequeue();
            if(currentNode.Width >= minRoomWidth * 2 || currentNode.Length >= minRoomLength * 2)
            {
                SplitTheSpace(currentNode, listToReturn, minRoomWidth, minRoomLength, graph);
            }
        }
        return listToReturn;
    }

    private void SplitTheSpace(BspRoomNode currentNode, List<BspRoomNode> listToReturn, int minRoomWidth, int minRoomLength, Queue<BspRoomNode> graph)
    {
        BspLine line = GetLineDividingSpace(
            currentNode.BottomLeftPoint,
            currentNode.TopRightPoint,
            minRoomWidth,
            minRoomLength
        );
        BspRoomNode node1, node2;
        if(line.Orientation == Orientation.Horizontal)
        {
            node1 = new(currentNode.BottomLeftPoint, new Vector2Int(currentNode.TopRightPoint.x, line.Coordinates.y), currentNode, currentNode.TreeLayerIndex + 1);
            node2 = new(new Vector2Int(currentNode.BottomLeftPoint.x, line.Coordinates.y), currentNode.TopRightPoint, currentNode, currentNode.TreeLayerIndex + 1);
        }
        else 
        {
            node1 = new(currentNode.BottomLeftPoint, new Vector2Int(line.Coordinates.x, currentNode.TopRightPoint.y), currentNode, currentNode.TreeLayerIndex + 1);
            node2 = new(new Vector2Int(line.Coordinates.x, currentNode.BottomLeftPoint.y), currentNode.TopRightPoint, currentNode, currentNode.TreeLayerIndex + 1);
        }
        AddNewNodeToCollection(listToReturn, graph, node1);
        AddNewNodeToCollection(listToReturn, graph, node2);
    }

    private void AddNewNodeToCollection(List<BspRoomNode> listToReturn, Queue<BspRoomNode> graph, BspRoomNode node)
    {
        listToReturn.Add(node);
        graph.Enqueue(node);
    }

    private BspLine GetLineDividingSpace(Vector2Int bottomLeftPoint, Vector2Int topRightPoint, int minRoomWidth, int minRoomLength)
    {
        Orientation orientation;
        bool widthStatus = (topRightPoint.x - bottomLeftPoint.x) >= minRoomWidth * 2;
        bool lengthStatus = (topRightPoint.y - bottomLeftPoint.y) >= minRoomLength * 2;
        if(lengthStatus && widthStatus)
        {
            orientation = (Orientation)Random.Range(0, 2);
        }
        else if(widthStatus)
        {
            orientation = Orientation.Vertical;
        }
        else
        {
            orientation = Orientation.Horizontal;
        }
        return new BspLine(orientation, GetCoordsForOrientation(
            orientation, 
            bottomLeftPoint, 
            topRightPoint, 
            minRoomWidth, 
            minRoomLength
        ));
    }

    private Vector2Int GetCoordsForOrientation(Orientation orientation, Vector2Int bottomLeftPoint, Vector2Int topRightPoint, int minRoomWidth, int minRoomLength)
    {
        Vector2Int coordinates = Vector2Int.zero;
        if(orientation == Orientation.Horizontal)
        {
            coordinates = new(0, Random.Range(bottomLeftPoint.y + minRoomLength, topRightPoint.y - minRoomLength));
        }
        else
        {
            coordinates = new(Random.Range(bottomLeftPoint.x + minRoomWidth, topRightPoint.x - minRoomWidth), 0);
        }
        return coordinates;
    }
}