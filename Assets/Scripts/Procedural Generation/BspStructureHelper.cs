using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public static class BspStructureHelper
{

    public static List<BspNode> ExtractLowestRooms(BspNode parentNode)
    {
        Queue<BspNode> nodesToCheck = new();
        List<BspNode> listToReturn = new();

        if(parentNode.GetChildrenNodeList.Count == 0)
        {
            return new List<BspNode>() { parentNode }; // break and return the only node
        }

        foreach(BspNode child in parentNode.GetChildrenNodeList)
        {
            nodesToCheck.Enqueue(child);
        }

        while(nodesToCheck.Count > 0)
        {
            BspNode currentNode = nodesToCheck.Dequeue();
            if(currentNode.GetChildrenNodeList.Count == 0)
            {
                listToReturn.Add(currentNode);
            }
            else
            {
                foreach(BspNode child in currentNode.GetChildrenNodeList)
                {
                    nodesToCheck.Enqueue(child);
                }
            }
        }

        return listToReturn;
    }

    public static Vector2Int GetBottomLeftPointBetween(Vector2Int boundaryLeftPoint, Vector2Int boundaryRightPoint, float pointModifier, int offset)
    {
        int minX = boundaryLeftPoint.x + offset;
        int maxX = boundaryRightPoint.x - offset;
        int minY = boundaryLeftPoint.y + offset;
        int maxY = boundaryRightPoint.y - offset;
        return new Vector2Int(
            Random.Range(minX, Mathf.RoundToInt(minX + (maxX - minX) * pointModifier)), 
            Random.Range(minY, Mathf.RoundToInt(minY + (maxY - minY) * pointModifier))
        );
    }

    public static Vector2Int GetTopRightPointBetween(Vector2Int boundaryLeftPoint, Vector2Int boundaryRightPoint, float pointModifier, int offset)
    {
        int minX = boundaryLeftPoint.x + offset;
        int maxX = boundaryRightPoint.x - offset;
        int minY = boundaryLeftPoint.y + offset;
        int maxY = boundaryRightPoint.y - offset;
        return new Vector2Int(
            Random.Range(Mathf.RoundToInt(minX + (maxX - minX) * pointModifier), maxX), 
            Random.Range(Mathf.RoundToInt(minY + (maxY - minY) * pointModifier), maxY)
        );
    }

    public static Vector2Int GetMiddlePoint(Vector2Int position1, Vector2Int position2)
    {
        Vector2 avg = (position1 + position2) / 2;
        return new Vector2Int((int)avg.x, (int)avg.y);
    }
}

public enum RelativePosition
{
    Up,
    Down,
    Right,
    Left,
}