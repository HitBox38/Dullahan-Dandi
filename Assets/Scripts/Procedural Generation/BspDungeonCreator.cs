using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;

public class BspDungeonCreator : MonoBehaviour
{
    public event Action<Room> OnRoomGenerated;
    public event Action OnBspGenerationDone;

    [Header("Rooms Division")]
    [SerializeField] private int dungeonWidth, dungeonLength, minRoomWidth, minRoomLength, maxIterations;

    [SerializeField, Range(0.0f, 0.3f)] private float roomBottomCornersModifier;
    [SerializeField, Range(0.7f, 1.0f)] private float roomTopCornersModifier;
    [SerializeField, Range(0, 2)] private int roomOffset;

    [SerializeField] private int corriderWidth;

    [Header("Rooms Visuality")]
    [SerializeField] private Material floorMaterial;

    //[SerializeField] private Mesh wallMesh, wallLowerMesh;
    //[SerializeField] private Material wallMaterial, wallLowerMaterial;
    [SerializeField] private GameObject treeWallPrefab;
    [SerializeField] private Vector3 wallSize;
    [SerializeField, Min(1)] private int wallsSpacing;
    [SerializeField] private Vector3 wallPositionNoiseRange, wallRotationNoiseRange, wallScaleNoiseRange, wallRenderingBoxSize;
    // [SerializeField, Range(.1f, 3)] private float wallNonRenderCameraSize = 1;
    [SerializeField] private GameObject wallColliderPrefab, doorPrefab;
    
    [SerializeField] private float horizontalWallOffset, horizontalDoorOffset;
    [SerializeField] private float verticalWallOffset, verticalDoorOffset;
    [SerializeField] private LayerMask treeModelsLayer;
    // private Camera unrenderWallsCamera;
    
    [Header("Rooms Functionality")]
    [SerializeField] private GameObject RoomControllerPrefab, corridorPrefab;
    
    private List<PossibleExteriorPoint> possibleVerticalDoorPos, possibleHorizontalDoorPos, possibleVerticalWallPos, possibleHorizontalWallPos; 

    // private List<Matrix4x4> wallUpperMatrices, wallLowerMatrices, wallUpperMatricesRenderable, wallLowerMatricesRenderable;
    // private RenderParams wallRenderParamsN, wallLowerRenderParamsN;

    private List<Room> roomList;
    private List<BspNode> bspRoomNodeList;

    private Enemy currentBossToSpawn;
    //private Plane[] prevPlanes;

    private void OnEnable()
    {
        RunsManager.OnCallGeneration += StartCreateDungeon;
        RunsManager.OnModifierForRoomGenerator += RoomGenerationMod;
        // SceneController.OnSceneMove += ResetWalls;
        RunsManager.OnUpdateBoss += ChangeBoss;
    }

    private void OnDisable()
    {
        RunsManager.OnCallGeneration -= StartCreateDungeon;
        RunsManager.OnModifierForRoomGenerator -= RoomGenerationMod;
        // SceneController.OnSceneMove -= ResetWalls;
        RunsManager.OnUpdateBoss -= ChangeBoss;
    }
    
    // private void ResetWalls(int obj)
    // {
    //     wallUpperMatrices = null;
    //     wallLowerMatrices = null;
    // }

    private void ChangeBoss(Enemy boss)
    {
        currentBossToSpawn = boss;
    }

    public void ReMakeDungeon()
    {
        CreateDungeon();
    }

    private void RoomGenerationMod(float num)
    {
        maxIterations = Mathf.RoundToInt(num);
    }

    private void StartCreateDungeon()
    {
        StartCoroutine(CreateDungeon());
    }

    private IEnumerator CreateDungeon()
    {
        BspDungeonGenerator generator = new(dungeonWidth, dungeonLength);
        List<BspNode> listOfRooms = generator.CalculateDungeon(maxIterations,
            minRoomWidth, minRoomLength, roomBottomCornersModifier, roomTopCornersModifier, roomOffset, corriderWidth);

        possibleHorizontalDoorPos = new();
        possibleVerticalDoorPos = new();
        possibleHorizontalWallPos = new();
        possibleVerticalWallPos = new();

        roomList = new();
        bspRoomNodeList = new();

        GameObject dungeonParent = new("Dungeon Parent");
        dungeonParent.transform.position = Vector3.zero;

        // unrenderWallsCamera = Camera.main.transform.parent.GetChild(1).GetComponent<Camera>();
        // RenderTexture rt = new(1, 1, 1, RenderTextureFormat.Default);
        // unrenderWallsCamera.targetTexture = rt;

        for(int i = 0; i < listOfRooms.Count; i++)
        {
            int roomIndex = listOfRooms[i].TreeLayerIndex;
            GameObject newRoom;
            bool isCorridor;
            Vector2 centerOfRoom = listOfRooms[i].ToRectInt().center;
            if(roomIndex != 0)
            {
                newRoom = Instantiate(RoomControllerPrefab, new Vector3(centerOfRoom.x, 0, centerOfRoom.y), Quaternion.identity, dungeonParent.transform); //new("Room " + roomIndex, typeof(Room), typeof(RoomRewards), typeof(BoxCollider));
                BspNode n = listOfRooms[i];
                newRoom.GetComponent<Room>().GetSetRoomNode = n;
                //newRoom.GetComponent<Room>().SetRoomIndex(roomList.Count);
                newRoom.name = "Room " + roomIndex;
                isCorridor = false;
                roomList.Add(newRoom.GetComponent<Room>());
                bspRoomNodeList.Add(n);
            }
            else
            {
                newRoom = Instantiate(corridorPrefab, new Vector3(centerOfRoom.x, 0, centerOfRoom.y), Quaternion.identity, dungeonParent.transform); // new("Corridor"); // TODO: add processing
                newRoom.GetComponent<Corridor>().GetSetCorridorNode = (BspCorridorNode)listOfRooms[i];
                isCorridor = true;
            }
            CreateFloor(listOfRooms[i].BottomLeftPoint, listOfRooms[i].TopRightPoint, newRoom, isCorridor);
            if(roomIndex != 0) OnRoomGenerated?.Invoke(newRoom.GetComponent<Room>());
        }
        // indexing the rooms
        List<Room> newTempRoomList = roomList.OrderByDescending(child => child.GetSetRoomNode.TreeLayerIndex).ToList();
        for(int i = 0; i < newTempRoomList.Count; i++)
        {
            newTempRoomList[i].SetRoomIndex(i);
        }

        yield return new WaitForSeconds(.025f);

        // Creating the boss room
        Room bossRoom = null;
        Vector2 firstRoomPosition = newTempRoomList[0].GetSetRoomNode.ToRectInt().center; // Reference point is the first room
        float maxDist = 0f; // Initialize max distance to zero

        for (int i = 0; i < newTempRoomList.Count; i++)
        {
            Room roomToCheck = newTempRoomList[i];
            float dist = Vector2.Distance(firstRoomPosition, roomToCheck.GetSetRoomNode.ToRectInt().center);
            Debug.Log($"The distance between {roomToCheck} from {roomList[0]} is - {dist}");
            if (dist > maxDist) // Check if this room is farther than the current farthest
            {
                bossRoom = roomToCheck;
                maxDist = dist; // Update max distance
            }
        }

        bossRoom.SetIsBossRoom(currentBossToSpawn); // Set the room

        CreateWalls();
        CreateDoors();
        OnBspGenerationDone?.Invoke();
    }

    /*
        private void Update()
        {
            RenderWalls();
        }

        private void RenderWalls()
        {
            if(wallUpperMatrices != null && wallLowerMatrices != null)
            {
                if(wallUpperMatricesRenderable.Count > 0 && wallLowerMatricesRenderable.Count > 0)
                {
                    Graphics.RenderMeshInstanced(wallRenderParamsN, wallMesh, 0, wallUpperMatricesRenderable.ToArray(), wallUpperMatricesRenderable.Count);
                    Graphics.RenderMeshInstanced(wallLowerRenderParamsN, wallLowerMesh, 0, wallLowerMatricesRenderable.ToArray(), wallLowerMatricesRenderable.Count);
                }
                Plane[] planes = GeometryUtility.CalculateFrustumPlanes(Camera.main);
                if(planes.Equals(prevPlanes)) 
                {
                    prevPlanes = planes;
                    return;
                }
                // unrenderWallsCamera.CopyFrom(Camera.main);
                // unrenderWallsCamera.aspect = Camera.main.aspect * wallNonRenderCameraSize;
                Plane[] expandedPlanes = GeometryUtility.CalculateFrustumPlanes(unrenderWallsCamera);
                // trees
                foreach (var matrix in wallUpperMatrices)
                {
                    Bounds bounds = new(matrix.GetColumn(3), wallRenderingBoxSize);

                    if (GeometryUtility.TestPlanesAABB(planes, bounds) && 
                    !wallUpperMatricesRenderable.Contains(matrix) && 
                    !GeometryUtility.TestPlanesAABB(expandedPlanes, bounds))
                    {
                        wallUpperMatricesRenderable.Add(matrix);
                    }
                    else if(wallUpperMatricesRenderable.Contains(matrix) && 
                    (!GeometryUtility.TestPlanesAABB(planes, bounds) || GeometryUtility.TestPlanesAABB(expandedPlanes, bounds)))
                    {
                        wallUpperMatricesRenderable.Remove(matrix);
                    }
                }
                // bushes
                foreach (var matrix in wallLowerMatrices)
                {
                    Bounds bounds = new(matrix.GetColumn(3), wallRenderingBoxSize);

                    if (GeometryUtility.TestPlanesAABB(planes, bounds) && !wallLowerMatricesRenderable.Contains(matrix))
                    {
                        wallLowerMatricesRenderable.Add(matrix);
                    }
                    else if(wallLowerMatricesRenderable.Contains(matrix) && !GeometryUtility.TestPlanesAABB(planes, bounds))
                    {
                        wallLowerMatricesRenderable.Remove(matrix);
                    }
                }
                prevPlanes = planes;
            }
        }
    */
    private void CreateWalls()
    {
        //wallUpperMatrices = new();
        //wallUpperMatricesRenderable = new();
        //wallLowerMatrices = new();
        //wallLowerMatricesRenderable = new();
        //wallRenderParamsN = new(wallMaterial);
        //wallLowerRenderParamsN = new(wallLowerMaterial);
        
        foreach(PossibleExteriorPoint wallPos in possibleHorizontalWallPos.FilterPositions(wallsSpacing))
        {
            if(wallPos.ParentRoom.TryGetComponent<Corridor>(out _))
            {
                // collider object
                Instantiate(wallColliderPrefab, wallPos.Point + Vector3.right * horizontalWallOffset, Quaternion.Euler(0, 90, 0), wallPos.ParentRoom.transform).transform.localScale = new(wallSize.x / wallSize.x, wallSize.y, wallSize.z);
                continue; // making corridors not render walls / trees
            } 
            // collider object
            Instantiate(wallColliderPrefab, wallPos.Point + Vector3.right * horizontalWallOffset, Quaternion.Euler(0, 90, 0), wallPos.ParentRoom.transform).transform.localScale = new(wallSize.x, wallSize.y, wallSize.z);
            // meshes
            Vector3 t = wallPos.Point + Vector3.right * horizontalWallOffset;
            // add randomness to position
            t += new Vector3(UnityEngine.Random.Range(-wallPositionNoiseRange.x, wallPositionNoiseRange.x), 
                                UnityEngine.Random.Range(-wallPositionNoiseRange.y, wallPositionNoiseRange.y),
                                UnityEngine.Random.Range(-wallPositionNoiseRange.z, wallPositionNoiseRange.z));
            
            Quaternion r = Quaternion.Euler(UnityEngine.Random.Range(-wallRotationNoiseRange.x, wallRotationNoiseRange.x), 90 + UnityEngine.Random.Range(-wallRotationNoiseRange.y, wallRotationNoiseRange.y), UnityEngine.Random.Range(-wallRotationNoiseRange.z, wallRotationNoiseRange.z));

            Vector3 s = Vector3.one + new Vector3(UnityEngine.Random.Range(-wallScaleNoiseRange.x, wallScaleNoiseRange.x), 
                                UnityEngine.Random.Range(-wallScaleNoiseRange.y, wallScaleNoiseRange.y),
                                UnityEngine.Random.Range(-wallScaleNoiseRange.z, wallScaleNoiseRange.z));

            //Matrix4x4 mat = Matrix4x4.TRS(t, r, s);
            //wallUpperMatrices.Add(mat);
            //wallLowerMatrices.Add(Matrix4x4.TRS(t, r, s / 4));
            GameObject tree = Instantiate(treeWallPrefab, t, r, wallPos.ParentRoom.transform);
            tree.transform.localScale = s;
            Renderer treeRenderer = tree.GetComponent<Renderer>();
            treeRenderer.allowOcclusionWhenDynamic = true;
        }

        foreach(PossibleExteriorPoint wallPos in possibleVerticalWallPos.FilterPositions(wallsSpacing))
        {
            if(wallPos.ParentRoom.TryGetComponent<Corridor>(out _))
            {
                // collider object
                Instantiate(wallColliderPrefab, wallPos.Point + Vector3.forward * verticalWallOffset, Quaternion.identity, wallPos.ParentRoom.transform).transform.localScale = new(wallSize.x / wallSize.x, wallSize.y, wallSize.z);
                continue;
            }
            // collider object
            Instantiate(wallColliderPrefab, wallPos.Point + Vector3.forward * verticalWallOffset, Quaternion.identity, wallPos.ParentRoom.transform).transform.localScale = new(wallSize.x, wallSize.y, wallSize.z);

            // meshes
            Vector3 t = wallPos.Point + Vector3.forward * verticalWallOffset;
            t += new Vector3(UnityEngine.Random.Range(-wallPositionNoiseRange.x, wallPositionNoiseRange.x), 
                                UnityEngine.Random.Range(-wallPositionNoiseRange.y, wallPositionNoiseRange.y),
                                UnityEngine.Random.Range(-wallPositionNoiseRange.z, wallPositionNoiseRange.z));
            
            Quaternion r = Quaternion.Euler(UnityEngine.Random.Range(-wallRotationNoiseRange.x, wallRotationNoiseRange.x), 90 + UnityEngine.Random.Range(-wallRotationNoiseRange.y, wallRotationNoiseRange.y), UnityEngine.Random.Range(-wallRotationNoiseRange.z, wallRotationNoiseRange.z));
            Vector3 s = Vector3.one + new Vector3(UnityEngine.Random.Range(-wallScaleNoiseRange.x, wallScaleNoiseRange.x), 
                                UnityEngine.Random.Range(-wallScaleNoiseRange.y, wallScaleNoiseRange.y),
                                UnityEngine.Random.Range(-wallScaleNoiseRange.z, wallScaleNoiseRange.z));

            //Matrix4x4 mat = Matrix4x4.TRS(t, r, s);
            //wallUpperMatrices.Add(mat);
            //wallLowerMatrices.Add(Matrix4x4.TRS(t, r, s / 4));
            GameObject tree = Instantiate(treeWallPrefab, t, r, wallPos.ParentRoom.transform);
            tree.transform.localScale = s;
            Renderer treeRenderer = tree.GetComponent<Renderer>();
            treeRenderer.allowOcclusionWhenDynamic = true;
        }
    }

    private void CreateDoors()
    {   
        foreach(PossibleExteriorPoint doorPos in possibleHorizontalDoorPos)
        {
            Vector3 pos = doorPos.Point + Vector3.right * horizontalDoorOffset;
            Quaternion rot = Quaternion.Euler(0, 90, 0);

            GameObject obj = Instantiate(doorPrefab, pos, rot, doorPos.ParentRoom.transform);
            Corridor corr =  doorPos.ParentRoom.GetComponent<Corridor>();
            corr.AddDoorToList(obj, doorPos.ConnectedRoom);
            corr.AddConnectedRoom(doorPos.ConnectedRoom);
            doorPos.ConnectedRoom.AddConnectedCorridor(corr);
        }

        foreach(PossibleExteriorPoint doorPos in possibleVerticalDoorPos)
        {
            Vector3 pos = doorPos.Point + Vector3.forward * verticalDoorOffset;
            Quaternion rot = Quaternion.identity;

            GameObject obj = Instantiate(doorPrefab, pos, rot, doorPos.ParentRoom.transform);
            Corridor corr =  doorPos.ParentRoom.GetComponent<Corridor>();
            corr.AddDoorToList(obj, doorPos.ConnectedRoom);
            corr.AddConnectedRoom(doorPos.ConnectedRoom);
            doorPos.ConnectedRoom.AddConnectedCorridor(corr);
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

        floorMesh.RecalculateNormals();
        floorMesh.RecalculateBounds();
        
        GameObject dungeonFloor;
        if(!isCorridor) dungeonFloor = room.transform.GetChild(1).gameObject;
        else dungeonFloor = room.transform.GetChild(0).gameObject;

        dungeonFloor.transform.position = Vector3.zero;
        dungeonFloor.transform.localScale = Vector3.one;
        dungeonFloor.GetComponent<MeshFilter>().mesh = floorMesh;
        dungeonFloor.GetComponent<MeshRenderer>().material = floorMaterial;
        dungeonFloor.GetComponent<MeshCollider>().sharedMesh = floorMesh;

        for (int row = (int)bottomLeftVertexPoint.x; row < (int)bottomRightVertexPoint.x; row++)
        {
            var wallPosition = new Vector3(row, 0, bottomLeftVertexPoint.z);
            AddWallPositionToLists(wallPosition, possibleHorizontalWallPos, possibleHorizontalDoorPos, room, isCorridor, true);
        }
        for (int row = (int)topLeftVertexPoint.x; row < (int)topRightCorner.x; row++)
        {
            var wallPosition = new Vector3(row, 0, topRightVertexPoint.z);
            AddWallPositionToLists(wallPosition, possibleHorizontalWallPos, possibleHorizontalDoorPos, room, isCorridor, true);
        }
        for (int col = (int)bottomLeftVertexPoint.z; col < (int)topLeftVertexPoint.z; col++)
        {
            var wallPosition = new Vector3(bottomLeftVertexPoint.x, 0, col);
            AddWallPositionToLists(wallPosition, possibleVerticalWallPos, possibleVerticalDoorPos, room, isCorridor, false);
        }
        for (int col = (int)bottomRightVertexPoint.z; col < (int)topRightVertexPoint.z; col++)
        {
            var wallPosition = new Vector3(bottomRightVertexPoint.x, 0, col);
            AddWallPositionToLists(wallPosition, possibleVerticalWallPos, possibleVerticalDoorPos, room, isCorridor, false);
        }
    }

    private void AddWallPositionToLists(Vector3 wallPosition, List<PossibleExteriorPoint> wallList, List<PossibleExteriorPoint> doorList, GameObject room, bool isCorridor, bool isHorizontal) //, bool horizontal)
    {
        Vector3Int point = Vector3Int.CeilToInt(wallPosition);
        // BspNode node = bspRoomNodeList.FirstOrDefault(s => 
        //     ((horizontal && (point.z >= s.ToRectInt().y && point.z <= s.ToRectInt().yMax)) || 
        //     (!horizontal && (point.x >= s.ToRectInt().x && point.x <= s.ToRectInt().xMax))));
        Room roomToReturn = room.GetComponent<Room>();
        
        PossibleExteriorPoint newPoint = new(point, room, roomToReturn);
        
        if(wallList.Contains(newPoint))
        {
            if(isCorridor)
            {
                BspNode node = null; //= bspRoomNodeList.SingleOrDefault(s => (!isHorizontal && (s.TopRightPoint.x == point.x || s.BottomLeftPoint.x == point.x)) || (isHorizontal && (s.TopRightPoint.y == point.z || s.BottomLeftPoint.y == point.z)));
                foreach(BspNode s in bspRoomNodeList)
                {
                    if((!isHorizontal && (s.TopRightPoint.x == point.x || s.BottomLeftPoint.x == point.x)) || (isHorizontal && (s.TopRightPoint.y == point.z || s.BottomLeftPoint.y == point.z)))
                    {
                        node = s;
                    }
                }
                //roomToReturn = roomList.SingleOrDefault(s => s.GetSetRoomNode.CompareNodes(node));
                foreach(Room roomFromList in roomList)
                {
                    if(roomFromList.GetSetRoomNode.IsOverlapping(node))
                    {
                        roomToReturn = roomFromList;
                    }
                }
            }
            newPoint.SetConnectedRoom(roomToReturn);
            doorList.Add(newPoint);
            wallList.Remove(newPoint);
        }
        else
        {
            wallList.Add(newPoint);
        }
    }
}

public class PossibleExteriorPoint
{
    public Vector3Int Point { get; private set; }
    public GameObject ParentRoom { get; private set; }
    public Room ConnectedRoom { get; private set; }

    public PossibleExteriorPoint(Vector3Int inPoint, GameObject room, Room node)
    {
        Point = inPoint;
        ParentRoom = room;
        ConnectedRoom = node;
    }

    public void SetConnectedRoom(Room room)
    {
        ConnectedRoom = room;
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