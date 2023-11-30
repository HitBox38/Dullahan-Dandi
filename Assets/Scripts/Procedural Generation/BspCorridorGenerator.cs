using System;
using System.Collections.Generic;
using System.Linq;

public class BpsCorridorGenerator
{
    public List<BspNode> CreateCorridor(List<BspRoomNode> allNodeCollection, int corriderWidth)
    {
        List<BspNode> corridorList = new();
        Queue<BspRoomNode> structuresToCheck = new(
            allNodeCollection.OrderByDescending(node => node.TreeLayerIndex).ToList()
        );
        while(structuresToCheck.Count > 0)
        {
            BspNode node = structuresToCheck.Dequeue();
            if(node.GetChildrenNodeList.Count == 0)
            {
                continue;
            }
            BspCorridorNode corridorNode = new(node.GetChildrenNodeList[0], node.GetChildrenNodeList[1], corriderWidth);
            corridorList.Add(corridorNode);
        }
        return corridorList;
    }
}