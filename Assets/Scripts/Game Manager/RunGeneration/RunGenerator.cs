using System.Collections.Generic;
using UnityEngine;
using System;

public class RunGenerator : MonoBehaviour
{
    public event Action<List<Room>> OnRoomsGenerated;
    [SerializeField] private Room[] roomPrefabs;
    [SerializeField] private Room bossRoomPrefab;
    [SerializeField] private int minRoomCount = 10;
    [SerializeField] private int maxRoomCount = 15;
    [SerializeField] private int generationTries = 3;

    private List<Room> roomBag;
    private Room lastRoom;
    private float roomMultiplier = 1;

    private void OnEnable()
    {
        RunsManager.OnRunStart += InitializeDungeon;
        RunsManager.OnModifierForRoomGenerator += RoomGenerationMod;
    }

    private void OnDisable()
    {
        RunsManager.OnRunStart -= InitializeDungeon;
        RunsManager.OnModifierForRoomGenerator -= RoomGenerationMod;
    }

    private void RoomGenerationMod(float num)
    {
        roomMultiplier = num;
    }

    private void InitializeDungeon()
    {
        InitializeRoomBag();
        GenerateDungeon();
    }

    private void InitializeRoomBag()
    {
        roomBag = new List<Room>(roomPrefabs);
    }

    private void GenerateDungeon()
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
                Room firstRoom = Instantiate(roomBag[rInd]);
                firstRoom.transform.position = Vector3.zero;
                firstRoom.isFirstRoom = true;
                instantiatedRooms.Add(firstRoom);
                lastRoom = firstRoom;
                roomBag.RemoveAt(rInd);
                continue;
            }
            else if(i == roomCount - 1) // last room boss room
            {
                // instantiate boss room
                Room bossRoom = PlaceRoom(bossRoomPrefab, instantiatedRooms[^1]);
                bossRoom.SetRoomIndex(i + 1);
                instantiatedRooms.Add(bossRoom);
                break;
            }

            for(int j = 0; j < generationTries; j++)
            {
                // foreach (Room room in instantiatedRooms)
                // {
                //     if (IsPointOverlapping(room, newRoom.anchorPoint.position) || IsPointOverlapping(room, newRoom.enterPoint.position))
                //     {
                //         Destroy(newRoom.gameObject);
                //         roomIndex = UnityEngine.Random.Range(0, roomBag.Count);
                //         newRoom = PlaceRoom(roomBag[roomIndex], lastRoom);
                //         newRoom.SetRoomIndex(i + 1);
                //     }
                //     else
                //     {
                //         int nextRoomIndex = UnityEngine.Random.Range(0, roomBag.Count);
                //         nextRoom = PlaceRoom(roomBag[nextRoomIndex], newRoom);
                //         if(IsPointOverlapping(room, nextRoom.anchorPoint.position))
                //         {
                //             Destroy(newRoom.gameObject);
                //             roomIndex = UnityEngine.Random.Range(0, roomBag.Count);
                //             newRoom = PlaceRoom(roomBag[roomIndex], lastRoom);
                //             newRoom.SetRoomIndex(i + 1);
                //             Destroy(nextRoom.gameObject);
                //         }
                //         else
                //         {
                //             Destroy(nextRoom.gameObject);
                //             break;
                //         }
                //     }
                // }
                
            }
            Room newRoom = TryPlaceRoom(lastRoom, instantiatedRooms);
            if(newRoom != null)
            {
                // If the new room was placed successfully, add it to the list of instantiated rooms
                instantiatedRooms.Add(newRoom);
                newRoom.SetRoomIndex(i + 1);
                lastRoom = newRoom;
                continue;
            }
            //instantiatedRooms.Add(newRoom);
            
            // lastRoomExit = newRoom.exitPoint.position;

            //lastRoom = newRoom;

            // Remove the instantiated room from the roomBag
            //roomBag.RemoveAt(roomIndex);
        }
        OnRoomsGenerated?.Invoke(instantiatedRooms);
    }

    private Room TryPlaceRoom(Room previousRoom, List<Room> instantiatedRooms)
    {
        int roomIndex = UnityEngine.Random.Range(0, roomBag.Count);
        Room newRoom = PlaceRoom(roomBag[roomIndex], previousRoom);

        // Check if the new room overlaps with any of the previous rooms
        foreach (Room room in instantiatedRooms)
        {
            if (IsOverlapping(room, newRoom))
            {
                // If the new room overlaps with a previous room, destroy it and return null
                Destroy(newRoom.gameObject);
                return TryPlaceRoom(previousRoom, instantiatedRooms);
            }
        }

        // If the new room does not overlap with any of the previous rooms, return it
        roomBag.RemoveAt(roomIndex);
        return newRoom;
    }

    private Room PlaceRoom(Room roomPrefab, Room previousRoom)
    {
        Room newRoom = Instantiate(roomPrefab);
        newRoom.transform.position = previousRoom.exitPoint.position;
        newRoom.transform.LookAt(previousRoom.anchorPoint.position);

        if(newRoom.roomType == RoomType.CornerTurnRight)
        {
            newRoom.transform.Rotate(new Vector3(0, -90, 0));
        }
        else if(newRoom.roomType == RoomType.CornerTurnLeft)
        {
            newRoom.transform.Rotate(new Vector3(0, 90, 0));
        }
        else if(newRoom.roomType == RoomType.LongRoom || newRoom.roomType == RoomType.NormalRoom)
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
}
