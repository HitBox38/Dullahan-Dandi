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

            int roomIndex = Random.Range(0, roomBag.Count);
            Room newRoom = Instantiate(roomBag[roomIndex]);
            newRoom.transform.position = lastRoomExit + newRoom.anchorPoint.localPosition;

            foreach (Room room in instantiatedRooms)
            {
                if (IsOverlapping(newRoom, room))
                {
                    Destroy(newRoom.gameObject);
                    return;
                }
            }

            instantiatedRooms.Add(newRoom);
            lastRoomExit = newRoom.exitPoint.position;

            // Remove the instantiated room from the roomBag
            roomBag.RemoveAt(roomIndex);
        }

        Room bossRoom = Instantiate(bossRoomPrefab);
        bossRoom.transform.position = lastRoomExit + bossRoom.enterPoint.localPosition;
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
