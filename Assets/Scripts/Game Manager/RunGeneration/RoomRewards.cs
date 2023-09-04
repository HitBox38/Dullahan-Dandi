using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class RoomRewards : MonoBehaviour
{

    public static event Action<Room> OnRoomRewardTaken;
    [SerializeField] private GameObject rewardsToSpawn;

    private Room room;
    private Reward reward;
    private Transform playerTransform;

    private void Awake()
    {
        room = GetComponent<Room>();
        playerTransform = FindObjectOfType<PlayerMovement>().transform;
    }

    private void OnEnable()
    {
        room.OnPlayerFinishedRoom += PlayerFinishedRoom;
    }

    private void OnDisable()
    {
        room.OnPlayerFinishedRoom -= PlayerFinishedRoom;
    }

    private void PlayerFinishedRoom(Room _)
    {
        if(reward || !playerTransform) return;
        Vector3 ranPosNearPlayer = playerTransform.position + (room.transform.position - playerTransform.position).normalized * 3;
        ranPosNearPlayer.y = 1.5f;
        reward = Instantiate(rewardsToSpawn, ranPosNearPlayer, Quaternion.identity).GetComponent<Reward>();
        reward.OnRewardGiven += RewardTaken;
    }

    private void RewardTaken()
    {
        OnRoomRewardTaken?.Invoke(room);
        reward.OnRewardGiven -= RewardTaken;
    }
}
