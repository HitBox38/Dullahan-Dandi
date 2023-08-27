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
    private Vector3 lastRoomExit;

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
        int roomCount = Random.Range(minRoomCount, maxRoomCount + 1);
        List<Room> placedRooms = new List<Room>();

        for (int i = 0; i < roomCount; i++)
        {
            if (currentRoomIndex >= roomBag.Count)
            {
                ShuffleRoomBag();
                currentRoomIndex = 0;
            }

            Room roomPrefab = (i == roomCount - 1) ? bossRoomPrefab : roomBag[currentRoomIndex];
            Room roomInstance = Instantiate(roomPrefab);

            // Position and rotate the room
            if (i > 0)
            {
                Vector3 entranceOffset = roomInstance.entrance.position - roomInstance.transform.position;
                roomInstance.transform.position = lastRoomExit - entranceOffset;

                // Debug log to check the rotation values
                Vector3 targetDirection = lastRoomExit - roomInstance.entrance.position;
                float angle = Vector3.SignedAngle(roomInstance.entrance.forward, targetDirection, Vector3.up);
                Debug.Log(roomInstance.name + " " + angle);

                // Adjust rotation using the suggested method
                roomInstance.transform.eulerAngles = new Vector3(0f, angle, 0f);
            }

            // Check for overlaps and adjust position if necessary
            foreach (Room placedRoom in placedRooms)
            {
                while (IsOverlapping(roomInstance, placedRoom))
                {
                    Vector3 direction = (roomInstance.exit.position - roomInstance.entrance.position).normalized;
                    roomInstance.transform.position += direction;
                }
            }

            placedRooms.Add(roomInstance);
            lastRoomExit = roomInstance.exit.position;

            currentRoomIndex++;
        }
    }

    // private void GenerateDungeon()
    // {
    //     int roomCount = Random.Range(minRoomCount, maxRoomCount + 1);
    //     List<Room> placedRooms = new List<Room>();

    //     // Define grid size and room size
    //     int gridSize = 5; // Adjust the grid size as needed
    //     float roomSize = 10f; // Adjust the room size as needed

    //     // Calculate the center position of the grid
    //     Vector3 gridCenter = Vector3.zero;

    //     // Calculate the starting position of the first room
    //     Vector3 startPosition = gridCenter - new Vector3((gridSize - 1) * roomSize * 0.5f, 0f, (gridSize - 1) * roomSize * 0.5f);

    //     for (int i = 0; i < roomCount; i++)
    //     {
    //         if (currentRoomIndex >= roomBag.Count)
    //         {
    //             ShuffleRoomBag();
    //             currentRoomIndex = 0;
    //         }

    //         Room roomPrefab = (i == roomCount - 1) ? bossRoomPrefab : roomBag[currentRoomIndex];
    //         Room roomInstance = Instantiate(roomPrefab);

    //         // Calculate the grid coordinates for the current room
    //         int xCoordinate = i % gridSize;
    //         int zCoordinate = i / gridSize;

    //         // Calculate the position of the current room based on the grid coordinates
    //         Vector3 roomPosition = startPosition + new Vector3(xCoordinate * roomSize, 0f, zCoordinate * roomSize);

    //         // Align the room based on the entrance and exit positions
    //         if (i > 0)
    //         {
    //             Room previousRoom = placedRooms[i - 1];
    //             Vector3 entranceOffset = roomInstance.entrance.position - roomInstance.transform.position;
    //             Vector3 exitOffset = previousRoom.exit.position - previousRoom.transform.position;
    //             roomPosition += exitOffset - entranceOffset;
    //         }

    //         roomInstance.transform.position = roomPosition;

    //         // Check for overlaps and adjust position if necessary
    //         foreach (Room placedRoom in placedRooms)
    //         {
    //             while (IsOverlapping(roomInstance, placedRoom))
    //             {
    //                 roomPosition += new Vector3(roomSize, 0f, 0f); // Adjust the direction of movement based on your grid layout
    //                 roomInstance.transform.position = roomPosition;
    //             }
    //         }

    //         placedRooms.Add(roomInstance);
    //         lastRoomExit = roomInstance.exit.position;

    //         currentRoomIndex++;
    //     }
    // }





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
        Vector3 room1Size = room1Collider.bounds.size;
        Quaternion room1Rotation = room1.transform.rotation;

        Collider[] overlappingColliders = Physics.OverlapBox(room1Center, room1Size / 2, room1Rotation);

        foreach (Collider collider in overlappingColliders)
        {
            if (collider == room2Collider)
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
            int randomIndex = Random.Range(i, roomBag.Count);
            roomBag[i] = roomBag[randomIndex];
            roomBag[randomIndex] = temp;
        }
    }
}
