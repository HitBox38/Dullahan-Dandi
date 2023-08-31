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

    private void Awake()
    {
        room = GetComponent<Room>();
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
        if(reward) return;
        reward = Instantiate(rewardsToSpawn, room.anchorPoint.position + Vector3.up * 1.5f, Quaternion.identity).GetComponent<Reward>();
        reward.OnRewardGiven += RewardTaken;
    }

    private void RewardTaken()
    {
        OnRoomRewardTaken?.Invoke(room);
        reward.OnRewardGiven -= RewardTaken;
    }
}
