using System.Collections.Generic;
using System.Linq;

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
        BinarySpacePatitioner bsp = new BinarySpacePatitioner(dungeonWidth, dungeonLength);
        allNodesCollection = bsp.PrepareNodeCollection(maxIterations, minRoomWidth, minRoomLength);
        List<BspNode> roomSpaces = BspStructureHelper.ExtractLowestRooms(bsp.GetRootNode);

        BspRoomGenerator roomGenerator = new(maxIterations, minRoomWidth, minRoomLength);
        List<BspRoomNode> roomList = roomGenerator.GenerateRoomsInGivenSpaces(roomSpaces, roomBottomCornersModifier, roomTopCornersModifier, roomOffset);

        BpsCorridorGenerator corridorGenerator = new();
        List<BspNode> corridorList = corridorGenerator.CreateCorridor(allNodesCollection, corridorWidth);
        
        return new List<BspNode>(roomList).Concat(corridorList).ToList();
    }
}