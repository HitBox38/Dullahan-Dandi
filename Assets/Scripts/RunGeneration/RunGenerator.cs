using System.Collections.Generic;
using UnityEngine;

public class DungeonGenerator : MonoBehaviour
{
    [SerializeField] private Room[] roomPrefabs;
    [SerializeField] private Room bossRoomPrefab;
    [SerializeField] private int minRoomCount = 10;
    [SerializeField] private int maxRoomCount = 15;

    private List<Room> roomBag;
    private int currentRoomIndex;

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

        for (int i = 0; i < roomCount; i++)
        {
            if (currentRoomIndex >= roomBag.Count)
            {
                ShuffleRoomBag();
                currentRoomIndex = 0;
            }

            Room roomPrefab = (i == roomCount - 1) ? bossRoomPrefab : roomBag[currentRoomIndex];
            Room roomInstance = Instantiate(roomPrefab);

            // Position the room
            roomInstance.transform.position = new Vector3(i * 10, 0, 0);

            currentRoomIndex++;
        }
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