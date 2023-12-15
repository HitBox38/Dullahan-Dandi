using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BpsCorridorGenerator
{
    public List<BspCorridorNode> CreateCorridor(List<BspRoomNode> allNodeCollection, int corriderWidth)
    {
        List<BspCorridorNode> corridorList = new();
        Queue<BspRoomNode> structuresToCheck = new(
            allNodeCollection.OrderByDescending(node => node.TreeLayerIndex).ToList()
        );

        while(structuresToCheck.Count > 0)
        {
            BspRoomNode node = structuresToCheck.Dequeue();
            if(node.GetChildrenNodeList.Count == 0)
            {
                continue;
            }
            BspCorridorNode corridorNode = new(node.GetChildrenNodeList[0], node.GetChildrenNodeList[1], corriderWidth);
            // node.GetChildrenNodeList[0].AddConnectedCorridor(corridorNode);
            // node.GetChildrenNodeList[0].AddConnectedRoom((BspRoomNode)node.GetChildrenNodeList[1]);
            // node.GetChildrenNodeList[1].AddConnectedCorridor(corridorNode);
            // node.GetChildrenNodeList[1].AddConnectedRoom((BspRoomNode)node.GetChildrenNodeList[0]);
            corridorList.Add(corridorNode);
        }
        return corridorList;
    }

    public void CleanUpCorridors(List<BspRoomNode> roomList, List<BspCorridorNode> inputCorridorList)
    {
        List<BspCorridorNode> corridorListTemp = new(inputCorridorList);

        foreach(BspCorridorNode corridor in corridorListTemp)
        {
            bool overlapped = false;
            foreach(BspRoomNode room in roomList)
            {
                if (room.IsOverlapping(corridor))
                {
                    overlapped = true;
                    break;
                }
            }
            foreach(BspCorridorNode corridorNode in inputCorridorList)
            {
                if (!corridorNode.CompareRoomConnections(corridor.GetConnectedRooms) && corridorNode.IsOverlapping(corridor)) // (corridorNode.GetConnectedRooms != corridor.GetConnectedRooms && corridorNode.IsOverlapping(corridor))
                {
                    overlapped = true;
                    break;
                }
            }
            if(overlapped)
            {
                inputCorridorList.Remove(corridor);
            }
        }
        foreach(BspCorridorNode corridor in inputCorridorList)
        {
            foreach(BspRoomNode room in roomList)
            {
                if(room.GetConnectedCorridors.Contains(corridor))
                {
                    room.RemoveConnectedCorridor(corridor);
                }
            }
        }
    }
}