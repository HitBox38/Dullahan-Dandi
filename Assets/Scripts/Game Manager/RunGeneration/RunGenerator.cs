using System.Collections.Generic;
using UnityEngine;

public class RunGenerator : MonoBehaviour
{
    [SerializeField] private Room[] roomPrefabs;
    [SerializeField] private Room bossRoomPrefab;
    [SerializeField] private int minRoomCount = 10;
    [SerializeField] private int maxRoomCount = 15;

    private List<Room> roomBag;
    private int currentRoomIndex;
    private Room lastRoom;

    private void Start()
    {
        InitializeRoomBag();
        GenerateDungeon();
    }

    private void InitializeRoomBag()
    {
        roomBag = new List<Room>(roomPrefabs);
        currentRoomIndex = 0;
    }

    private void GenerateDungeon()
    {
        ShuffleRoomBag();

        List<Room> instantiatedRooms = new List<Room>();
        int roomCount = Random.Range(minRoomCount, maxRoomCount + 1);

        for (int i = 0; i < roomCount; i++)
        {
            if (roomBag.Count == 0)
            {
                InitializeRoomBag();
                ShuffleRoomBag();
            }

            if(i == 0)
            {
                
                int rInd = Random.Range(0, roomBag.Count);
                Room firstRoom = Instantiate(roomBag[rInd]);
                firstRoom.transform.position = Vector3.zero;
                instantiatedRooms.Add(firstRoom);
                lastRoom = firstRoom;
                roomBag.RemoveAt(rInd);
                continue;
            }

            int roomIndex = Random.Range(0, roomBag.Count);
            Room newRoom = Instantiate(roomBag[roomIndex]);
            // newRoom.transform.position = lastRoomExit + newRoom.anchorPoint.localPosition;

            // Calculate the direction of the lastRoomExit
            Vector3 direction = lastRoom.exitPoint.position - lastRoom.anchorPoint.position;

            // Create a rotation that looks along the direction
            Quaternion rotation = Quaternion.LookRotation(direction);

            if(newRoom.isLong)
            {
                
                // Apply the rotation to the newRoom's transform
                // Move the entire new room so that the enter point of the new room aligns with the exit point of the last room
                // Debug.Log(lastRoom.exitPoint.position - newRoom.transform.InverseTransformPoint(newRoom.anchorPoint.position));
                // if(lastRoom.isCorner)
                // {
                // }
                // else
                // {
                //     newRoom.transform.SetPositionAndRotation(lastRoom.exitPoint.position - newRoom.transform.InverseTransformPoint(newRoom.anchorPoint.position), rotation);
                // }
                newRoom.transform.SetPositionAndRotation(lastRoom.exitPoint.position - rotation * newRoom.transform.InverseTransformPoint(newRoom.anchorPoint.position), rotation);
            }
            else
            {
                // newRoom.transform.SetPositionAndRotation(lastRoom.exitPoint.position - newRoom.anchorPoint.localPosition, rotation);
                newRoom.transform.SetPositionAndRotation(lastRoom.exitPoint.position, rotation);
            }

            foreach (Room room in instantiatedRooms)
            {
                if (IsOverlapping(newRoom, room))
                {
                    Destroy(newRoom.gameObject);
                    i--;
                    continue;
                }
            }

            instantiatedRooms.Add(newRoom);
            
            // lastRoomExit = newRoom.exitPoint.position;
            lastRoom = newRoom;

            // Remove the instantiated room from the roomBag
            roomBag.RemoveAt(roomIndex);
        }
        Room bossRoom = Instantiate(bossRoomPrefab);
        Vector3 dir = lastRoom.exitPoint.position - lastRoom.anchorPoint.position;
        Quaternion rot = Quaternion.LookRotation(dir);
        bossRoom.transform.SetPositionAndRotation(lastRoom.exitPoint.position - rot * bossRoom.transform.InverseTransformPoint(bossRoom.anchorPoint.position), rot);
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
            int randomIndex = Random.Range(i, roomBag.Count);
            roomBag[i] = roomBag[randomIndex];
            roomBag[randomIndex] = temp;
        }
    }
}
