using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BspNode
{
    
    private List<BspNode> childrenNodeList;
    public List<BspNode> GetChildrenNodeList => childrenNodeList;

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
        parent = parentNode;
        if(parentNode != null)
        {
            parentNode.AddChild(this);
        }
    }

    public void AddChild(BspNode node)
    {
        childrenNodeList.Add(node);
    }

    public void RemoveChild(BspNode node)
    {
        childrenNodeList.Remove(node);
    }

}
