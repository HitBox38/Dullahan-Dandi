using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class RunGenerator : MonoBehaviour
{
    /*
    public event Action<Room> OnRoomGenerated;
    public event Action<Room> OnBranchRoomAfterRemove;
    [SerializeField] private Room[] roomPrefabs;
    [SerializeField] private Room bossRoomPrefab;
    [SerializeField] private int minRoomCount = 10;
    [SerializeField] private int maxRoomCount = 15;
    [SerializeField] private int generationTries = 3;

    private List<Room> roomBag;
    private Room lastRoom;
    private float roomMultiplier = 1;
    private RunsManager runsManager;
    private bool isBranchedRoom = false;

    private void OnEnable()
    {
        runsManager = GetComponent<RunsManager>();
        RunsManager.OnRunStart += InitializeDungeon;
        RunsManager.OnModifierForRoomGenerator += RoomGenerationMod;
        Room.OnPlayerEnterRoom += PlayerEnteredRoom;
    }

    private void OnDisable()
    {
        RunsManager.OnRunStart -= InitializeDungeon;
        RunsManager.OnModifierForRoomGenerator -= RoomGenerationMod;
        Room.OnPlayerEnterRoom -= PlayerEnteredRoom;
    }

    private void RoomGenerationMod(float num)
    {
        roomMultiplier = num;
    }

    private void PlayerEnteredRoom(Room room)
    {
        if(lastRoom.roomType == RoomType.Branching && room.GetRoomIndex > lastRoom.GetRoomIndex && isBranchedRoom) 
        {
            lastRoom = room;
            isBranchedRoom = false;

            if(lastRoom != runsManager.GetRoomsLeftForPlayer[0])
            {
                OnBranchRoomAfterRemove?.Invoke(runsManager.GetRoomsLeftForPlayer[0]);
            }
            else
            {
                OnBranchRoomAfterRemove?.Invoke(runsManager.GetRoomsLeftForPlayer[1]);
            }
        } 
    }

    private void InitializeDungeon()
    {
        isBranchedRoom = false;
        lastRoom = null;
        InitializeRoomBag();
        StartCoroutine(GenerateDungeon());
    }

    private void InitializeRoomBag()
    {
        roomBag = new List<Room>(roomPrefabs);
    }

    private IEnumerator GenerateDungeon()
    {
        ShuffleRoomBag();

        List<Room> instantiatedRooms = new();
        int roomCount = Mathf.RoundToInt(UnityEngine.Random.Range(minRoomCount, maxRoomCount + 1) * roomMultiplier);

        for (int i = 0; i < roomCount; i++)
        {
            if (roomBag.Count == 0)
            {
                InitializeRoomBag();
                ShuffleRoomBag();
            }

            if(i == 0)
            {
                int rInd = UnityEngine.Random.Range(0, roomBag.Count);
                while(roomBag[rInd].roomType == RoomType.Branching)
                {
                    rInd = UnityEngine.Random.Range(0, roomBag.Count);
                    yield return null;
                }
                Room firstRoom = Instantiate(roomBag[rInd]);
                firstRoom.transform.position = Vector3.zero;
                firstRoom.isFirstRoom = true;
                instantiatedRooms.Add(firstRoom);
                lastRoom = firstRoom;
                roomBag.RemoveAt(rInd);
                OnRoomGenerated?.Invoke(firstRoom);
                continue;
            }
            else if(i == roomCount - 1) // last room boss room
            {
                // instantiate boss room
                Room bossRoom = PlaceRoom(bossRoomPrefab, instantiatedRooms[^1], lastRoom.exitPoints[0]);
                bossRoom.SetRoomIndex(i + 1);
                instantiatedRooms.Add(bossRoom);
                OnRoomGenerated?.Invoke(bossRoom);
                yield return null;
                break;
            }

            Room newRoom = TryPlaceRoom(lastRoom, instantiatedRooms, lastRoom.exitPoints[0]);
            //int roomIndex = UnityEngine.Random.Range(0, roomBag.Count);
            //Room newRoom = PlaceRoom(roomBag[roomIndex], lastRoom, lastRoom.exitPoints[0]);
            if(newRoom != null)
            {
                // If the new room was placed successfully, add it to the list of instantiated rooms
                instantiatedRooms.Add(newRoom);
                newRoom.SetRoomIndex(i + 1);
                lastRoom = newRoom;
                OnRoomGenerated?.Invoke(newRoom);
                if (newRoom.roomType == RoomType.Branching)
                {
                    HandleBranchingRoom(newRoom, instantiatedRooms);
                    isBranchedRoom = true;
                }
            }
            yield return new WaitForSeconds(0.25f);
            while(isBranchedRoom)
            {
                yield return null;
            }
        }
    }

    private void HandleBranchingRoom(Room branchingRoom, List<Room> instantiatedRooms)
    {
        if (roomBag.Count == 0)
        {
            InitializeRoomBag();
            ShuffleRoomBag();
        }
        int roomIndex = UnityEngine.Random.Range(0, roomBag.Count);
        while(roomBag[roomIndex].roomType == RoomType.Branching)
        {
            roomIndex = UnityEngine.Random.Range(0, roomBag.Count);
        }
        foreach (Transform exitPoint in branchingRoom.exitPoints)
        {
            //Room newRoom = TryPlaceRoom(branchingRoom, instantiatedRooms, exitPoint);
            Room newRoom = PlaceRoom(roomBag[roomIndex], branchingRoom, exitPoint);
            // If the new room does not overlap with any of the previous rooms, return it

            if (newRoom != null)
            {
                // If the new room was placed successfully, add it to the list of instantiated rooms
                instantiatedRooms.Add(newRoom);
                newRoom.SetRoomIndex(instantiatedRooms.Count);
                OnRoomGenerated?.Invoke(newRoom);
            }
        }
        roomBag.RemoveAt(roomIndex);
    }

    private Room TryPlaceRoom(Room previousRoom, List<Room> instantiatedRooms, Transform exitPoint)
    {
        if(roomBag.Count == 0)
        {
            InitializeRoomBag();
            ShuffleRoomBag();
        }
        int roomIndex = UnityEngine.Random.Range(0, roomBag.Count);
        Room newRoom = PlaceRoom(roomBag[roomIndex], previousRoom, exitPoint);

        // Check if the new room overlaps with any of the previous rooms -- CURRENTLY NOT WORKING AND BUGGIN THE SYSTEM
        // foreach (Room room in instantiatedRooms)
        // {
        //     if (IsOverlapping(room, newRoom))
        //     {
        //         // If the new room overlaps with a previous room, destroy it and return null
        //         if(instantiatedRooms.Contains(room)) instantiatedRooms.Remove(room);
        //         Destroy(newRoom.gameObject);
        //         return TryPlaceRoom(previousRoom, instantiatedRooms, exitPoint);
        //     }
        // }

        // If the new room does not overlap with any of the previous rooms, return it
        roomBag.RemoveAt(roomIndex);
        return newRoom;
    }

    private Room PlaceRoom(Room roomPrefab, Room previousRoom, Transform exitPoint)
    {
        Room newRoom = Instantiate(roomPrefab);
        //newRoom.transform.position = previousRoom.exitPoint.position;
        newRoom.transform.position = exitPoint.position;
        newRoom.transform.LookAt(previousRoom.anchorPoint.position);

        if(newRoom.roomType == RoomType.CornerTurnRight)
        {
            newRoom.transform.Rotate(new Vector3(0, -90, 0));
        }
        else if(newRoom.roomType == RoomType.CornerTurnLeft)
        {
            newRoom.transform.Rotate(new Vector3(0, 90, 0));
        }
        else// if(newRoom.roomType == RoomType.LongRoom || newRoom.roomType == RoomType.NormalRoom || newRoom.roomType == RoomType.Branching)
        {
            newRoom.transform.Rotate(new Vector3(0, 180, 0));
        }
        return newRoom;
    }

    private bool IsPointOverlapping(Room room, Vector3 point)
    {
        return room.GetComponent<Collider>().bounds.Contains(point);
    }

    private bool IsOverlapping(Room room1, Room room2)
    {
        Collider room1Collider = room1.GetComponent<Collider>();
        Collider room2Collider = room2.GetComponent<Collider>();

        if (room1Collider == null || room2Collider == null)
        {
            Debug.LogError("Rooms must have a Collider component.");
            return false;
        }

        Bounds room1Bounds = room1Collider.bounds;
        // Bounds room2Bounds = room2Collider.bounds;

        Collider[] results = new Collider[1];
        int numOverlapping = Physics.OverlapBoxNonAlloc(room1Bounds.center, room1Bounds.extents * .85f, results, room1.transform.rotation);

        for (int i = 0; i < numOverlapping; i++)
        {
            if (results[i] == room2Collider)
            {
                return true;
            }
        }

        return false;
    }

    private void ShuffleRoomBag()
    {
        for (int i = 0; i < roomBag.Count; i++)
        {
            Room temp = roomBag[i];
            int randomIndex = UnityEngine.Random.Range(i, roomBag.Count);
            roomBag[i] = roomBag[randomIndex];
            roomBag[randomIndex] = temp;
        }
    }
    */
}
