using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public abstract class BspNode
{
    
    private List<BspNode> childrenNodeList;
    public List<BspNode> GetChildrenNodeList => childrenNodeList;

    private List<BspCorridorNode> connectedCorridors;
    public List<BspCorridorNode> GetConnectedCorridors => connectedCorridors;

    private List<BspRoomNode> connectedRooms;
    public List<BspRoomNode> GetConnectedRooms => connectedRooms;

    public bool visited = false;
    public Vector2Int BottomLeftPoint;
    public Vector2Int BottomRightPoint;
    public Vector2Int TopLeftPoint;
    public Vector2Int TopRightPoint;

    public BspNode parent;

    public int TreeLayerIndex;

    public BspNode(BspNode parentNode)
    {
        childrenNodeList = new();
        connectedCorridors = new();
        connectedRooms = new();
        parent = parentNode;
        parentNode?.AddChild(this);
    }

    public void AddChild(BspNode node)
    {
        childrenNodeList.Add(node);
    }

    public void RemoveChild(BspNode node)
    {
        childrenNodeList.Remove(node);
    }

    public void AddConnectedCorridor(BspCorridorNode corridorNode)
    {
        connectedCorridors.Add(corridorNode);
        corridorNode.AddConnectedRoom((BspRoomNode)this);
    }

    public void RemoveConnectedCorridor(BspCorridorNode corridorNode)
    {
        connectedCorridors.Remove(corridorNode);
    }

    public void AddConnectedRoom(BspRoomNode room)
    {
        connectedRooms.Add(room);
    }

    public void RemoveConnectedRoom(BspRoomNode room)
    {
        connectedRooms.Remove(room);
    }

    public bool CompareRoomConnections(List<BspRoomNode> otherNodeConnections)
    {
        return Enumerable.SequenceEqual(connectedRooms, otherNodeConnections);
    }

    public RectInt ToRectInt()
    {
        int width = TopRightPoint.x - BottomLeftPoint.x;
        int height = TopRightPoint.y - BottomLeftPoint.y;
        return new RectInt(BottomLeftPoint.x, BottomLeftPoint.y, width, height);
    }

    public bool IsOverlapping(BspNode other)
    {
        RectInt room1 = this.ToRectInt();
        RectInt room2 = other.ToRectInt();
        return room1.Overlaps(room2);
    }
    public bool CompareNodes(BspNode otherNode)
    {
        RectInt rect1 = this.ToRectInt();
        RectInt rect2 = otherNode.ToRectInt();
        return rect1.Equals(rect2);
    }

}
