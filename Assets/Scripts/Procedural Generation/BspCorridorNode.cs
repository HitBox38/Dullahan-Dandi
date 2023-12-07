using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BspCorridorNode : BspNode
{
    private readonly BspNode structure1;
    private readonly BspNode structure2;
    private readonly int corriderWidth;
    private readonly int modifierFromWall = 1;

    public BspNode GetStructure1 => structure1;
    public BspNode GetStructure2 => structure2;

    public BspCorridorNode(BspNode node1, BspNode node2, int corriderWidth) : base(null)
    {
        this.corriderWidth = corriderWidth;
        structure1 = node1;
        // node1.AddConnectedCorridor(this);
        structure2 = node2;
        //AddConnectedRoom((BspRoomNode)structure1);
        //AddConnectedRoom((BspRoomNode)structure2);
        // node2.AddConnectedCorridor(this);
        GenerateCorridor();
    }

    private void GenerateCorridor()
    {
        RelativePosition relativePositionOfStructure2 = GetRelativePositionBetweenStructures();
        switch(relativePositionOfStructure2)
        {
            case RelativePosition.Up:
                ProcessRoomRelationUpDown(structure1, structure2);
                break;
            case RelativePosition.Down:
                ProcessRoomRelationUpDown(structure2, structure1);
                break;
            case RelativePosition.Right:
                ProcessRoomRelationRightLeft(structure1, structure2);
                break;
            case RelativePosition.Left:
                ProcessRoomRelationRightLeft(structure2, structure1);
                break;
            default:
                break;
        }
    }

    private void ProcessRoomRelationRightLeft(BspNode inStructure1, BspNode inStructure2)
    {
        BspNode leftStructure = null;
        List<BspNode> leftStructureChildren = BspStructureHelper.ExtractLowestRooms(inStructure1);
        BspNode rightStructure = null;
        List<BspNode> rightStructureChildren = BspStructureHelper.ExtractLowestRooms(inStructure2);

        List<BspNode> sortedLeftStructure = leftStructureChildren.OrderByDescending(child => child.TopRightPoint.x).ToList();
        if(sortedLeftStructure.Count == 1)
        {
            leftStructure = sortedLeftStructure[0];
        }
        else
        {
            int maxX = sortedLeftStructure[0].TopRightPoint.x;
            sortedLeftStructure = sortedLeftStructure.Where(children => Mathf.Abs(maxX - children.TopRightPoint.x) < 7).ToList();
            int index = Random.Range(0, sortedLeftStructure.Count);
            leftStructure = sortedLeftStructure[index];
        }

        List<BspNode> possibleNeighborsInRightList = rightStructureChildren.Where(child => GetValidYForNeighbourLeftRight(leftStructure.TopRightPoint, 
            leftStructure.BottomRightPoint, child.TopLeftPoint, child.BottomLeftPoint) != -1).OrderBy(child => child.BottomRightPoint.x).ToList();
        if(possibleNeighborsInRightList.Count <= 0)
        {
            rightStructure = inStructure2;
        }
        else
        {
            rightStructure = possibleNeighborsInRightList[0];
        }
        int y = GetValidYForNeighbourLeftRight(leftStructure.TopLeftPoint, leftStructure.BottomRightPoint,
            rightStructure.TopLeftPoint, rightStructure.BottomLeftPoint);
        while(y == -1 && sortedLeftStructure.Count > 1)
        {
            sortedLeftStructure = sortedLeftStructure.Where(child => child.TopLeftPoint.y != leftStructure.TopLeftPoint.y).ToList();
            leftStructure = sortedLeftStructure[0];
            y = GetValidYForNeighbourLeftRight(leftStructure.TopLeftPoint, leftStructure.BottomRightPoint,
                rightStructure.TopLeftPoint, rightStructure.BottomLeftPoint);
        }
        BottomLeftPoint = new(leftStructure.BottomRightPoint.x, y);
        TopRightPoint = new(rightStructure.TopLeftPoint.x, y + corriderWidth);
    }

    private int GetValidYForNeighbourLeftRight(Vector2Int leftPointUp, Vector2Int leftPointDown, Vector2Int rightPointUp, Vector2Int rightPointDown)
    {
        if(rightPointUp.y >= leftPointUp.y && leftPointDown.y >= rightPointDown.y)
        {
            return BspStructureHelper.GetMiddlePoint(
                leftPointDown + new Vector2Int(0, modifierFromWall),
                leftPointUp - new Vector2Int(0, corriderWidth + modifierFromWall)
            ).y;
        }
        if(rightPointUp.y <= leftPointUp.y && leftPointDown.y <= rightPointDown.y)
        {
            return BspStructureHelper.GetMiddlePoint(
                rightPointDown + new Vector2Int(0, modifierFromWall),
                rightPointUp - new Vector2Int(0, corriderWidth + modifierFromWall)
                ).y;
        }
        if(leftPointUp.y >= rightPointDown.y && leftPointUp.y <= rightPointUp.y)
        {
            return BspStructureHelper.GetMiddlePoint(
                rightPointDown + new Vector2Int(0, modifierFromWall),
                leftPointUp - new Vector2Int(0, corriderWidth + modifierFromWall)
                ).y;
        }        
        if(leftPointDown.y >= rightPointDown.y && leftPointDown.y <= rightPointUp.y)
        {
            return BspStructureHelper.GetMiddlePoint(
                leftPointDown + new Vector2Int(0, modifierFromWall),
                rightPointUp - new Vector2Int(0, corriderWidth + modifierFromWall)
                ).y;
        }

        return -1;
    }

    private void ProcessRoomRelationUpDown(BspNode inStructure1, BspNode inStructure2)
    {
        BspNode bottomStructure = null;
        List<BspNode> structureBottomChildren = BspStructureHelper.ExtractLowestRooms(inStructure1);
        BspNode topStructure = null;
        List<BspNode> structureAboveChildren = BspStructureHelper.ExtractLowestRooms(inStructure2);

        List<BspNode> sortedBottomStructure = structureBottomChildren.OrderByDescending(child => child.TopRightPoint.y).ToList();
        if(sortedBottomStructure.Count == 1)
        {
            bottomStructure = structureBottomChildren[0];
        }
        else
        {
            int maxY = sortedBottomStructure[0].TopLeftPoint.y;
            sortedBottomStructure = sortedBottomStructure.Where(child => Mathf.Abs(maxY - child.TopLeftPoint.y) < 7).ToList();
            int index = Random.Range(0, sortedBottomStructure.Count);
            bottomStructure = sortedBottomStructure[index];
        }
   
        List<BspNode> possibleNeighboursInTopStructure = structureAboveChildren.Where(child => 
            GetValidXForNeighbourTopDown(bottomStructure.TopLeftPoint, bottomStructure.TopRightPoint, child.BottomLeftPoint, child.BottomRightPoint) != -1).OrderBy(child => child.BottomRightPoint.y).ToList();
        if(possibleNeighboursInTopStructure.Count == 0)
        {
            topStructure = structure2;
        }
        else
        {
            topStructure = possibleNeighboursInTopStructure[0];
        }

        int x = GetValidXForNeighbourTopDown(bottomStructure.TopLeftPoint, bottomStructure.TopRightPoint, topStructure.BottomLeftPoint, topStructure.BottomRightPoint);
        while(x == -1 && sortedBottomStructure.Count > 1)
        {
            sortedBottomStructure = sortedBottomStructure.Where(child => child.TopLeftPoint.x != topStructure.TopLeftPoint.x).ToList();
            bottomStructure = sortedBottomStructure[0];
            x = GetValidXForNeighbourTopDown(bottomStructure.TopLeftPoint, bottomStructure.TopRightPoint, topStructure.BottomLeftPoint, topStructure.BottomRightPoint);
        }
        BottomLeftPoint = new(x, bottomStructure.TopLeftPoint.y);
        TopRightPoint = new(x + corriderWidth, topStructure.BottomLeftPoint.y);
    }

    private int GetValidXForNeighbourTopDown(Vector2Int bottomNodeLeft, Vector2Int bottomNodeRight, Vector2Int topNodeLeft, Vector2Int topNodeRight)
    {
        if(topNodeLeft.x < bottomNodeLeft.x && bottomNodeRight.x < topNodeRight.x)
        {
            return BspStructureHelper.GetMiddlePoint(
            bottomNodeLeft + new Vector2Int(modifierFromWall, 0),
            bottomNodeRight - new Vector2Int(corriderWidth + modifierFromWall, 0)
            ).x;
        }
        if(topNodeLeft.x >= bottomNodeLeft.x && bottomNodeRight.x >= topNodeRight.x)
        {
            return BspStructureHelper.GetMiddlePoint(
                topNodeLeft + new Vector2Int(modifierFromWall, 0),
                topNodeRight - new Vector2Int(corriderWidth + modifierFromWall, 0)
            ).x;
        }
        if(bottomNodeLeft.x >= topNodeLeft.x && bottomNodeLeft.x <= topNodeRight.x)
        {
            return BspStructureHelper.GetMiddlePoint(
                bottomNodeLeft + new Vector2Int(modifierFromWall, 0),
                topNodeRight - new Vector2Int(corriderWidth + modifierFromWall, 0)
            ).x;
        }
        if(bottomNodeRight.x <= topNodeRight.x && bottomNodeRight.x >= topNodeLeft.x)
        {
            return BspStructureHelper.GetMiddlePoint(
                topNodeLeft + new Vector2Int(modifierFromWall, 0),
                bottomNodeRight - new Vector2Int(corriderWidth + modifierFromWall, 0)
            ).x;
        }

        return -1;
    }

    private RelativePosition GetRelativePositionBetweenStructures()
    {
        Vector2 middlePointStucture1Temp = (structure1.TopRightPoint + structure1.BottomLeftPoint) / 2;
        Vector2 middlePointStucture2Temp = (structure2.TopRightPoint + structure2.BottomLeftPoint) / 2;
        float angle = CalculateAngle(middlePointStucture1Temp, middlePointStucture2Temp);
        if((angle < 45 && angle >= 0) || (angle > -45 && angle < 0))
        {
            return RelativePosition.Right;
        }
        else if(angle > 45 && angle < 135)
        {
            return RelativePosition.Up;
        }
        else if(angle > -135 && angle < -45)
        {
            return RelativePosition.Down;
        }
        else
        {
            return RelativePosition.Left;
        }
    }

    private float CalculateAngle(Vector2 middlePointStucture1Temp, Vector2 middlePointStucture2Temp)
    {
        return Mathf.Atan2(middlePointStucture2Temp.y - middlePointStucture1Temp.y, 
            middlePointStucture2Temp.x - middlePointStucture1Temp.x) * Mathf.Rad2Deg;
    }
}