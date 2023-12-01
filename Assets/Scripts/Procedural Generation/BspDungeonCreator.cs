using System;
using System.Collections.Generic;
using UnityEngine;

public class BspDungeonCreator : MonoBehaviour
{
    [SerializeField] private int dungeonWidth, dungeonLength, minRoomWidth, minRoomLength, maxIterations;

    [SerializeField, Range(0.0f, 0.3f)] private float roomBottomCornersModifier;
    [SerializeField, Range(0.7f, 1.0f)] private float roomTopCornersModifier;
    [SerializeField, Range(0, 2)] private int roomOffset;

    [SerializeField] private int corriderWidth;

    [SerializeField] private Material floorMaterial;

    [SerializeField] private Mesh wallMesh;
    [SerializeField] private Material wallMaterial;
    [SerializeField] private Vector2 wallSize;

    private List<Vector3Int> possibleVerticalDoorPos, possibleHorizontalDoorPos, possibleVerticalWallPos, possibleHorizontalWallPos; 

    private List<Matrix4x4> wallMatricesN;

    private void Start()
    {
        CreateDungeon();
    }

    private void CreateDungeon()
    {
        BspDungeonGenerator generator = new(dungeonWidth, dungeonLength);
        List<BspNode> listOfRooms = generator.CalculateDungeon(maxIterations,
            minRoomWidth, minRoomLength, roomBottomCornersModifier, roomTopCornersModifier, roomOffset, corriderWidth);

        possibleHorizontalDoorPos = new();
        possibleVerticalDoorPos = new();
        possibleHorizontalWallPos = new();
        possibleVerticalWallPos = new();

        GameObject wallParent = new("WallParnet");
        wallParent.transform.SetParent(transform);

        for(int i = 0; i < listOfRooms.Count; i++)
        {
            CreateFloor(listOfRooms[i].BottomLeftPoint, listOfRooms[i].TopRightPoint);
        }
        CreateWalls(wallParent);
    }

    private void Update()
    {
        RenderWalls();
    }

    private void RenderWalls()
    {
        if(wallMatricesN != null)
        {
            Graphics.DrawMeshInstanced(wallMesh, 0, wallMaterial, wallMatricesN.ToArray(), wallMatricesN.Count);
        }
    }

    private void CreateWalls(GameObject wallParent)
    {
        wallMatricesN = new List<Matrix4x4>(); 

        foreach(Vector3Int wallPos in possibleHorizontalWallPos)
        {
            Vector3 t = wallPos;
            Quaternion r = Quaternion.Euler(0, 90, 0);
            Vector3 s = Vector3.one;

            Matrix4x4 mat = Matrix4x4.TRS(t, r, s);
            wallMatricesN.Add(mat);
        }

        foreach(Vector3Int wallPos in possibleVerticalWallPos)
        {
            Vector3 t = wallPos;
            Quaternion r = Quaternion.identity;
            Vector3 s = Vector3.one;

            Matrix4x4 mat = Matrix4x4.TRS(t, r, s);
            wallMatricesN.Add(mat);
        }
    }

    private void CreateFloor(Vector2 bottomLeftCorner, Vector2 topRightCorner)
    {
        Vector3 bottomLeftVertexPoint = new(bottomLeftCorner.x, 0, bottomLeftCorner.y);
        Vector3 bottomRightVertexPoint = new(topRightCorner.x, 0, bottomLeftCorner.y);
        Vector3 topLeftVertexPoint = new(bottomLeftCorner.x, 0, topRightCorner.y);
        Vector3 topRightVertexPoint = new(topRightCorner.x, 0, topRightCorner.y);

        Vector3[] vertices = new Vector3[] { topLeftVertexPoint, topRightVertexPoint, bottomLeftVertexPoint, bottomRightVertexPoint };

        Vector2[] uv = new Vector2[vertices.Length];
        for(int i = 0; i < uv.Length; i++)
        {
            uv[i] = new(vertices[i].x, vertices[i].z);
        }

        int[] triangles = new int[] { 0, 1, 2, 2, 1, 3 };

        Mesh floorMesh = new()
        {
            vertices = vertices,
            uv = uv,
            triangles = triangles
        };

        GameObject dungeonFloor = new("Floor Mesh " + bottomLeftCorner, typeof(MeshFilter), typeof(MeshRenderer));

        dungeonFloor.transform.position = Vector3.zero;
        dungeonFloor.transform.localScale = Vector3.one;
        dungeonFloor.GetComponent<MeshFilter>().mesh = floorMesh;
        dungeonFloor.GetComponent<MeshRenderer>().material = floorMaterial;
        dungeonFloor.transform.SetParent(transform);

        for (int row = (int)bottomLeftVertexPoint.x; row < (int)bottomRightVertexPoint.x; row++)
        {
            var wallPosition = new Vector3(row, 0, bottomLeftVertexPoint.z);
            AddWallPositionToLists(wallPosition, possibleHorizontalWallPos, possibleHorizontalDoorPos);
        }
        for (int row = (int)topLeftVertexPoint.x; row < (int)topRightCorner.x; row++)
        {
            var wallPosition = new Vector3(row, 0, topRightVertexPoint.z);
            AddWallPositionToLists(wallPosition, possibleHorizontalWallPos, possibleHorizontalDoorPos);
        }
        for (int col = (int)bottomLeftVertexPoint.z; col < (int)topLeftVertexPoint.z; col++)
        {
            var wallPosition = new Vector3(bottomLeftVertexPoint.x, 0, col);
            AddWallPositionToLists(wallPosition, possibleVerticalWallPos, possibleVerticalDoorPos);
        }
        for (int col = (int)bottomRightVertexPoint.z; col < (int)topRightVertexPoint.z; col++)
        {
            var wallPosition = new Vector3(bottomRightVertexPoint.x, 0, col);
            AddWallPositionToLists(wallPosition, possibleVerticalWallPos, possibleVerticalDoorPos);
        }
    }

    private void AddWallPositionToLists(Vector3 wallPosition, List<Vector3Int> wallList, List<Vector3Int> doorList)
    {
        Vector3Int point = Vector3Int.CeilToInt(wallPosition);

        if(wallList.Contains(point))
        {
            doorList.Add(point);
            wallList.Remove(point);
        }
        else
        {
            wallList.Add(point);
        }
    }
}