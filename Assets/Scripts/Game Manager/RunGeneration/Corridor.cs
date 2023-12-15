using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;

public class Corridor : MonoBehaviour
{
    public BspCorridorNode GetSetCorridorNode { get => corridorNode; set => corridorNode = value; }
    private BspCorridorNode corridorNode;
    
    private BoxCollider col;

    public List<DungeonDoor> Doors { get; private set; } = new();

    private List<Room> connectedRooms = new();
    
    private bool doorsOpen = false;

    private void OnEnable()
    {
        col = GetComponent<BoxCollider>();
        StartCoroutine(EnableCoroutine());
    }

    private IEnumerator EnableCoroutine()
    {
        while(corridorNode == null)
        {
            yield return null;
        }
        // start the room calculation
        CalculateCorridor();
    }

    private void CalculateCorridor()
    {
        Vector2 sizeOfRoom = corridorNode.ToRectInt().size;
        col.size = new(sizeOfRoom.x, 10, sizeOfRoom.y);
    }

    public void AddDoorToList(GameObject doorObject, Room connectedRoom)
    {
        Doors.Add(new DungeonDoor(doorObject, connectedRoom));
    }

    public void AddConnectedRoom(Room room)
    {
        if(!connectedRooms.Contains(room)) connectedRooms.Add(room);
    }

    private void OnTriggerEnter(Collider col)
    {
        if(col.CompareTag("Player") && !doorsOpen)
        {
            // player entered the corridor from a room
            foreach(DungeonDoor door in Doors)
            {
                door.doorObject.transform.DOMoveY(-5f, .75f);
            }
            doorsOpen = true;
        }
    }

    // private void OnTriggerExit(Collider col)
    // {
    //     if(col.CompareTag("Player"))
    //     {
    //         // player exited the corridor into a room
    //         foreach(DungeonDoor door in Doors)
    //         {
    //             door.doorObject.transform.DOMoveY(0f, .75f);
    //         }
    //     }
    // }
}

public class DungeonDoor
{
    public GameObject doorObject { get; private set; }
    public Room ConnectedRoom { get; private set; }

    public DungeonDoor(GameObject obj, Room room)
    {
        doorObject = obj;
        ConnectedRoom = room;
    }
}