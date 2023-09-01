using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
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
    private Room nextRoom;

    private void OnEnable()
    {
        RunsManager.OnRunStart += InitializeDungeon;
    }

    private void OnDisable()
    {
        RunsManager.OnRunStart -= InitializeDungeon;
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
        int roomCount = UnityEngine.Random.Range(minRoomCount, maxRoomCount + 1);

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
                Room bossRoom = Instantiate(bossRoomPrefab);
                Vector3 dir = lastRoom.exitPoint.position - lastRoom.anchorPoint.position;
                Quaternion rot = Quaternion.LookRotation(dir);
                bossRoom.transform.SetPositionAndRotation(lastRoom.exitPoint.position - rot * bossRoom.transform.InverseTransformPoint(bossRoom.anchorPoint.position), rot);
                
                foreach (Room room in instantiatedRooms)
                {
                    if (IsPointOverlapping(room, bossRoom.anchorPoint.position) || IsPointOverlapping(room, bossRoom.enterPoint.position))
                    {
                        Destroy(bossRoom.gameObject);
                        instantiatedRooms.Remove(lastRoom);
                        Destroy(lastRoom.gameObject);
                        Room previousLastRoom = instantiatedRooms[^1];
                        instantiatedRooms.Remove(previousLastRoom);
                        Destroy(previousLastRoom.gameObject); // destroying 3 newer rooms
                        Room cornerRoom = Instantiate(roomPrefabs[2]); // corner // to be changed with something prettier``````
                        instantiatedRooms.Add(cornerRoom);
                        lastRoom = cornerRoom;
                        bossRoom = Instantiate(bossRoomPrefab);
                        dir = lastRoom.exitPoint.position - lastRoom.anchorPoint.position;
                        rot = Quaternion.LookRotation(dir);
                        bossRoom.transform.SetPositionAndRotation(lastRoom.exitPoint.position - rot * bossRoom.transform.InverseTransformPoint(bossRoom.anchorPoint.position), rot);

                    }
                    else
                    {
                        break;
                    }
                }

                instantiatedRooms.Add(bossRoom);
                break;
            }

            int roomIndex = UnityEngine.Random.Range(0, roomBag.Count);
            Room newRoom = PlaceRoom(roomIndex, lastRoom);
            for(int j = 0; j < generationTries; j++)
            {
                foreach (Room room in instantiatedRooms)
                {
                    if (IsPointOverlapping(room, newRoom.anchorPoint.position) || IsPointOverlapping(room, newRoom.enterPoint.position))
                    {
                        Destroy(newRoom.gameObject);
                        roomIndex = UnityEngine.Random.Range(0, roomBag.Count);
                        newRoom = PlaceRoom(roomIndex, lastRoom);
                    }
                    else
                    {
                        int nextRoomIndex = UnityEngine.Random.Range(0, roomBag.Count);
                        nextRoom = PlaceRoom(nextRoomIndex, newRoom);
                        if(IsPointOverlapping(room, nextRoom.anchorPoint.position))
                        {
                            Destroy(newRoom.gameObject);
                            roomIndex = UnityEngine.Random.Range(0, roomBag.Count);
                            newRoom = PlaceRoom(roomIndex, lastRoom);
                            Destroy(nextRoom.gameObject);
                        }
                        else
                        {
                            Destroy(nextRoom.gameObject);
                            break;
                        }
                    }
                }
            }
            

            instantiatedRooms.Add(newRoom);
            
            // lastRoomExit = newRoom.exitPoint.position;
            lastRoom = newRoom;

            // Remove the instantiated room from the roomBag
            roomBag.RemoveAt(roomIndex);
        }
        OnRoomsGenerated?.Invoke(instantiatedRooms);
    }

    private Room PlaceRoom(int roomIndex, Room previousRoom)
    {
        Room newRoom = Instantiate(roomBag[roomIndex]);
        // newRoom.transform.position = lastRoomExit + newRoom.anchorPoint.localPosition;

        // Calculate the direction of the lastRoomExit
        Vector3 direction = previousRoom.exitPoint.position - previousRoom.anchorPoint.position;

        // Create a rotation that looks along the direction
        Quaternion rotation = Quaternion.LookRotation(direction);

        if(newRoom.roomType == RoomType.LongRoom)
        {
            // Apply the rotation to the newRoom's transform
            // Move the entire new room so that the enter point of the new room aligns with the exit point of the last room
            newRoom.transform.SetPositionAndRotation(previousRoom.exitPoint.position - rotation * newRoom.transform.InverseTransformPoint(newRoom.anchorPoint.position), rotation);
        }
        else if(newRoom.roomType == RoomType.CornerTurnRight)
        {
            rotation = Quaternion.Inverse(rotation);
            newRoom.transform.SetPositionAndRotation(previousRoom.exitPoint.position, rotation);
        }
        else if(newRoom.roomType == RoomType.CornerTurnLeft)
        {
            Quaternion q = Quaternion.identity;
            if(previousRoom.roomType == RoomType.CornerTurnRight)
            {
                q = Quaternion.Inverse(rotation);
            }
            // newRoom.transform.SetPositionAndRotation(lastRoom.exitPoint.position - newRoom.anchorPoint.localPosition, rotation);
            newRoom.transform.SetPositionAndRotation(previousRoom.exitPoint.position, rotation * q);
        }
        else
        {
            newRoom.transform.SetPositionAndRotation(previousRoom.exitPoint.position, rotation);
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

        Vector3 room1Center = room1Collider.bounds.center;
        Vector3 room2Center = room2Collider.bounds.center;
        Vector3 room1Size = room1Collider.bounds.size;
        Vector3 room2Size = room2Collider.bounds.size;
        // Quaternion room1Rotation = room1.transform.rotation;
        // Quaternion room2Rotation = room2.transform.rotation;

        Bounds room1Bounds = new(room1Center, room1Size);
        Bounds room2Bounds = new(room2Center, room2Size);

        if(room1Bounds.Intersects(room2Bounds))
        {
            return true;
        }

        //Collider[] overlappingColliders = Physics.OverlapBox(room1Center, room1Size / 2, room1Rotation);

        // foreach (Collider collider in overlappingColliders)
        // {
        //     if (collider.gameObject == room2Collider.gameObject)
        //     {
        //         return true;
        //     }
        // }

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
