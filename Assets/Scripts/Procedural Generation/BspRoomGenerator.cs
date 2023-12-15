using System;
using System.Collections.Generic;
using UnityEngine;

public class BspRoomGenerator
{
    private int maxIterations;
    private int minRoomWidth;
    private int minRoomLength;

    public BspRoomGenerator(int _maxIterations, int _minRoomWidth, int _minRoomLength)
    {
        maxIterations = _maxIterations;
        minRoomWidth = _minRoomWidth;
        minRoomLength = _minRoomLength;
    }

    public List<BspRoomNode> GenerateRoomsInGivenSpaces(List<BspNode> roomSpaces, float roomBottomCornersModifier, float roomTopCornersModifier, int roomOffset)
    {
        List<BspRoomNode> listToReturn = new();
        foreach(BspNode space in roomSpaces)
        {
            Vector2Int newBottomLeftPoint = BspStructureHelper.GetBottomLeftPointBetween(space.BottomLeftPoint, space.TopRightPoint, roomBottomCornersModifier, roomOffset);
            Vector2Int newTopRightPoint = BspStructureHelper.GetTopRightPointBetween(space.BottomLeftPoint, space.TopRightPoint, roomTopCornersModifier, roomOffset);
            
            space.BottomLeftPoint = newBottomLeftPoint;
            space.TopRightPoint = newTopRightPoint;
            
            space.BottomRightPoint = new(newTopRightPoint.x, newBottomLeftPoint.y);
            space.TopLeftPoint = new(newBottomLeftPoint.x, newTopRightPoint.y);
            listToReturn.Add((BspRoomNode)space);
        }
        return listToReturn;
    }
}