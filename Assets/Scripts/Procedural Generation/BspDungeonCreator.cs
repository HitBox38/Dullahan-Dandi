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
    [SerializeField] private Vector3 wallSize;
    
    [SerializeField] private GameObject wallColliderPrefab;

    [SerializeField] private float horizontalWallOffset;
    [SerializeField] private float verticalWallOffset;

    private List<Vector3Int> possibleVerticalDoorPos, possibleHorizontalDoorPos, possibleVerticalWallPos, possibleHorizontalWallPos; 

    private List<Matrix4x4> wallMatricesN;
    private RenderParams wallRenderParamsN;

    private void Start()
    {
        CreateDungeon();
    }

    public void ReMakeDungeon()
    {
        CreateDungeon();
    }

    private void CreateDungeon()
    {
        DestroyAllChildren();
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
            //Graphics.DrawMeshInstanced(wallMesh, 0, wallMaterial, wallMatricesN.ToArray(), wallMatricesN.Count);
            Graphics.RenderMeshInstanced(wallRenderParamsN, wallMesh, 0, wallMatricesN.ToArray(), wallMatricesN.Count);
        }
    }

    private void CreateWalls(GameObject wallParent)
    {
        wallMatricesN = new List<Matrix4x4>(); 
        wallRenderParamsN = new(wallMaterial);

        foreach(Vector3Int wallPos in possibleHorizontalWallPos)
        {
            // meshes
            Vector3 t = wallPos + Vector3.right * horizontalWallOffset;

            Quaternion r = Quaternion.Euler(0, 90, 0);
            Vector3 s = new(wallSize.x, wallSize.y, wallSize.z);

            Matrix4x4 mat = Matrix4x4.TRS(t, r, s);
            wallMatricesN.Add(mat);

            // collider object
            Instantiate(wallColliderPrefab, t, r, wallParent.transform).transform.localScale = s;
        }

        foreach(Vector3Int wallPos in possibleVerticalWallPos)
        {
            // meshes
            Vector3 t = wallPos + Vector3.forward * verticalWallOffset;
            Quaternion r = Quaternion.identity;
            Vector3 s = new(wallSize.x, wallSize.y, wallSize.z);

            Matrix4x4 mat = Matrix4x4.TRS(t, r, s);
            wallMatricesN.Add(mat);

            // collider object
            Instantiate(wallColliderPrefab, t, r, wallParent.transform).transform.localScale = s;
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

        GameObject dungeonFloor = new("Floor Mesh " + bottomLeftCorner, typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider));

        dungeonFloor.transform.position = Vector3.zero;
        dungeonFloor.transform.localScale = Vector3.one;
        dungeonFloor.GetComponent<MeshFilter>().mesh = floorMesh;
        dungeonFloor.GetComponent<MeshRenderer>().material = floorMaterial;
        dungeonFloor.GetComponent<MeshCollider>().sharedMesh = floorMesh;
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

    private void DestroyAllChildren()
    {
        while(transform.childCount != 0)
        {
            foreach(Transform item in transform)
            {
                DestroyImmediate(item.gameObject);
            }
        }
    }
}