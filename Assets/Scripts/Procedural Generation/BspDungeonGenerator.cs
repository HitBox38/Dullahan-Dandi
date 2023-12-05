using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BspDungeonGenerator
{
    List<BspRoomNode> allNodesCollection = new();
    private readonly int dungeonWidth;
    private readonly int dungeonLength;
    
    public BspDungeonGenerator(int dungeonWidth, int dungeonLength)
    {
        this.dungeonWidth = dungeonWidth;
        this.dungeonLength = dungeonLength;
    }

    public List<BspNode> CalculateDungeon(int maxIterations, int minRoomWidth, int minRoomLength, float roomBottomCornersModifier, float roomTopCornersModifier, int roomOffset, int corridorWidth)
    {
        BinarySpacePatitioner bsp = new(dungeonWidth, dungeonLength);
        allNodesCollection = bsp.PrepareNodeCollection(maxIterations, minRoomWidth, minRoomLength);
        List<BspNode> roomSpaces = BspStructureHelper.ExtractLowestRooms(bsp.GetRootNode);

        BspRoomGenerator roomGenerator = new(maxIterations, minRoomWidth, minRoomLength);
        List<BspRoomNode> roomList = roomGenerator.GenerateRoomsInGivenSpaces(roomSpaces, roomBottomCornersModifier, roomTopCornersModifier, roomOffset);

        BpsCorridorGenerator corridorGenerator = new();
        List<BspCorridorNode> corridorList = corridorGenerator.CreateCorridor(allNodesCollection, corridorWidth);
        //List<BspNode> corridorListCulled = new(corridorList);
        // corridorGenerator.CleanUpCorridors(roomList, corridorList);

        return new List<BspNode>(roomList).Concat(corridorList).ToList();
    }
}