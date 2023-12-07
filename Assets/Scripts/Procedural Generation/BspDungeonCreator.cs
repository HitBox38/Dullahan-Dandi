using System;
using System.Collections.Generic;
using UnityEngine;

public class BspDungeonCreator : MonoBehaviour
{
    public event Action<Room> OnRoomGenerated;

    [SerializeField] private int dungeonWidth, dungeonLength, minRoomWidth, minRoomLength, maxIterations;

    [SerializeField, Range(0.0f, 0.3f)] private float roomBottomCornersModifier;
    [SerializeField, Range(0.7f, 1.0f)] private float roomTopCornersModifier;
    [SerializeField, Range(0, 2)] private int roomOffset;

    [SerializeField] private int corriderWidth;

    [SerializeField] private Material floorMaterial;

    [SerializeField] private Mesh wallMesh;
    [SerializeField] private Material wallMaterial;
    [SerializeField] private Vector3 wallSize;
    
    [SerializeField] private GameObject wallColliderPrefab, doorPrefab;

    [SerializeField] private float horizontalWallOffset, horizontalDoorOffset;
    [SerializeField] private float verticalWallOffset, verticalDoorOffset;

    [SerializeField] private GameObject RoomControllerPrefab;
    
    private List<PossibleExteriorPoint> possibleVerticalDoorPos, possibleHorizontalDoorPos, possibleVerticalWallPos, possibleHorizontalWallPos; 

    private List<Matrix4x4> wallMatricesN;
    private RenderParams wallRenderParamsN;

    private void OnEnable()
    {
        RunsManager.OnRunStart += CreateDungeon;
        RunsManager.OnModifierForRoomGenerator += RoomGenerationMod;
    }

    private void OnDisable()
    {
        RunsManager.OnRunStart -= CreateDungeon;
        RunsManager.OnModifierForRoomGenerator -= RoomGenerationMod;

    }

    public void ReMakeDungeon()
    {
        CreateDungeon();
    }

    private void RoomGenerationMod(float num)
    {
        maxIterations = Mathf.RoundToInt(num);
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

        GameObject dungeonParent = new("Dungeon Parent");
        dungeonParent.transform.position = Vector3.zero;
        // GameObject wallParent = new("WallParnet");
        // GameObject doorParent = new("DoorParnet");
        // wallParent.transform.SetParent(transform);
        // doorParent.transform.SetParent(transform);

        for(int i = 0; i < listOfRooms.Count; i++)
        {
            int roomIndex = listOfRooms[i].TreeLayerIndex;
            GameObject newRoom;
            bool isCorridor;
            //
            // TODO: Make the Room Script take the BspNode room and process it to make the game work
            //
            if(roomIndex != 0)
            {
                Vector2 centerOfRoom = listOfRooms[i].ToRectInt().center;
                newRoom = Instantiate(RoomControllerPrefab, new Vector3(centerOfRoom.x, 0, centerOfRoom.y), Quaternion.identity, dungeonParent.transform); //new("Room " + roomIndex, typeof(Room), typeof(RoomRewards), typeof(BoxCollider));
                newRoom.GetComponent<Room>().GetSetRoomNode = (BspRoomNode)listOfRooms[i];
                newRoom.name = "Room " + roomIndex;
                isCorridor = false;
            }
            else
            {
                newRoom = new("Corridor"); // TODO: add processing
                newRoom.transform.SetParent(transform);
                isCorridor = true;
            }
            CreateFloor(listOfRooms[i].BottomLeftPoint, listOfRooms[i].TopRightPoint, newRoom, isCorridor);
            if(roomIndex != 0) OnRoomGenerated?.Invoke(newRoom.GetComponent<Room>());
        }
        CreateWalls();
        CreateDoors();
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

    private void CreateWalls()
    {
        wallMatricesN = new List<Matrix4x4>(); 
        wallRenderParamsN = new(wallMaterial);

        foreach(PossibleExteriorPoint wallPos in possibleHorizontalWallPos)
        {
            // meshes
            Vector3 t = wallPos.Point + Vector3.right * horizontalWallOffset;
            Quaternion r = Quaternion.Euler(0, 90, 0);
            Vector3 s = new(wallSize.x, wallSize.y, wallSize.z);

            Matrix4x4 mat = Matrix4x4.TRS(t, r, s);
            wallMatricesN.Add(mat);
            
            // collider object
            Instantiate(wallColliderPrefab, t, r, wallPos.ParentRoom.transform).transform.localScale = s;
        }

        foreach(PossibleExteriorPoint wallPos in possibleVerticalWallPos)
        {
            // meshes
            Vector3 t = wallPos.Point + Vector3.forward * verticalWallOffset;
            Quaternion r = Quaternion.identity;
            Vector3 s = new(wallSize.x, wallSize.y, wallSize.z);

            Matrix4x4 mat = Matrix4x4.TRS(t, r, s);
            wallMatricesN.Add(mat);

            // collider object
            Instantiate(wallColliderPrefab, t, r, wallPos.ParentRoom.transform).transform.localScale = s;
        }
    }

    private void CreateDoors()
    {   
        foreach(PossibleExteriorPoint doorPos in possibleHorizontalDoorPos)
        {
            Vector3 pos = doorPos.Point + Vector3.right * horizontalDoorOffset;
            Quaternion rot = Quaternion.Euler(0, 90, 0);
            //Vector3 scale = new(corriderWidth, wallSize.y, wallSize.z);

            Instantiate(doorPrefab, pos, rot, doorPos.ParentRoom.transform);//.transform.localScale = scale;
        }

        foreach(PossibleExteriorPoint doorPos in possibleVerticalDoorPos)
        {
            Vector3 pos = doorPos.Point + Vector3.forward * verticalDoorOffset;
            Quaternion rot = Quaternion.identity;
            //Vector3 scale = new(corriderWidth, wallSize.y, wallSize.z);

            Instantiate(doorPrefab, pos, rot, doorPos.ParentRoom.transform);//.transform.localScale = scale;
        }
    }

    private void CreateFloor(Vector2 bottomLeftCorner, Vector2 topRightCorner, GameObject room, bool isCorridor)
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
        GameObject dungeonFloor;
        if(!isCorridor) dungeonFloor = room.transform.GetChild(1).gameObject;
        else dungeonFloor = new("Floor Mesh " + bottomLeftCorner, typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider));
        
        // dungeonFloor.transform.SetParent(null);
        dungeonFloor.transform.position = Vector3.zero;
        dungeonFloor.transform.localScale = Vector3.one;
        dungeonFloor.GetComponent<MeshFilter>().mesh = floorMesh;
        dungeonFloor.GetComponent<MeshRenderer>().material = floorMaterial;
        dungeonFloor.GetComponent<MeshCollider>().sharedMesh = floorMesh;
        // dungeonFloor.transform.SetParent(room.transform);

        for (int row = (int)bottomLeftVertexPoint.x; row < (int)bottomRightVertexPoint.x; row++)
        {
            var wallPosition = new Vector3(row, 0, bottomLeftVertexPoint.z);
            AddWallPositionToLists(wallPosition, possibleHorizontalWallPos, possibleHorizontalDoorPos, room);
        }
        for (int row = (int)topLeftVertexPoint.x; row < (int)topRightCorner.x; row++)
        {
            var wallPosition = new Vector3(row, 0, topRightVertexPoint.z);
            AddWallPositionToLists(wallPosition, possibleHorizontalWallPos, possibleHorizontalDoorPos, room);
        }
        for (int col = (int)bottomLeftVertexPoint.z; col < (int)topLeftVertexPoint.z; col++)
        {
            var wallPosition = new Vector3(bottomLeftVertexPoint.x, 0, col);
            AddWallPositionToLists(wallPosition, possibleVerticalWallPos, possibleVerticalDoorPos, room);
        }
        for (int col = (int)bottomRightVertexPoint.z; col < (int)topRightVertexPoint.z; col++)
        {
            var wallPosition = new Vector3(bottomRightVertexPoint.x, 0, col);
            AddWallPositionToLists(wallPosition, possibleVerticalWallPos, possibleVerticalDoorPos, room);
        }
    }

    private void AddWallPositionToLists(Vector3 wallPosition, List<PossibleExteriorPoint> wallList, List<PossibleExteriorPoint> doorList, GameObject room)
    {
        Vector3Int point = Vector3Int.CeilToInt(wallPosition);

        PossibleExteriorPoint newPoint = new(point, room);
        
        if(wallList.Contains(newPoint))
        {
            doorList.Add(newPoint);
            wallList.Remove(newPoint);
        }
        else
        {
            wallList.Add(newPoint);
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

public class PossibleExteriorPoint
{
    public Vector3Int Point { get; private set; }
    public GameObject ParentRoom { get; private set; }
    public PossibleExteriorPoint(Vector3Int inPoint, GameObject room)
    {
        Point = inPoint;
        ParentRoom = room;
    }

    public override bool Equals(object obj)
    {
        if (obj == null || GetType() != obj.GetType())
        {
            return false;
        }

        PossibleExteriorPoint other = (PossibleExteriorPoint)obj;
        return Point.Equals(other.Point);
    }

    public override int GetHashCode()
    {
        return Point.GetHashCode();
    }
}