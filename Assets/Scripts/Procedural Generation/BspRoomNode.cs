using System.Collections.Generic;
using UnityEngine;

public class BspRoomNode : BspNode
{
    public BspRoomNode(Vector2Int bottomLeftCorner, Vector2Int topRightCorner, BspNode parentNode, int index) : base(parentNode)
    {
        BottomLeftPoint = bottomLeftCorner;
        TopRightPoint = topRightCorner;
        BottomRightPoint = new(topRightCorner.x, bottomLeftCorner.y);
        TopLeftPoint = new(bottomLeftCorner.x, topRightCorner.y);
        TreeLayerIndex = index;
    }

    public int Width => (int)(TopRightPoint.x - BottomLeftPoint.x);
    public int Length => (int)(TopRightPoint.y - BottomLeftPoint.y);

    public Room ParentRoom;
}