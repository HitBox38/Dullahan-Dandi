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

    [SerializeField] private WallsGenerator wallsPrefab;

    private void Start()
    {
        CreateDungeon();
    }

    private void CreateDungeon()
    {
        BspDungeonGenerator generator = new(dungeonWidth, dungeonLength);
        List<BspNode> listOfRooms = generator.CalculateDungeon(maxIterations,
            minRoomWidth, minRoomLength, roomBottomCornersModifier, roomTopCornersModifier, roomOffset, corriderWidth);

        for(int i = 0; i < listOfRooms.Count; i++)
        {
            CreateFloor(listOfRooms[i].BottomLeftPoint, listOfRooms[i].TopRightPoint);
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
        dungeonFloor.transform.parent = transform;


    }
}