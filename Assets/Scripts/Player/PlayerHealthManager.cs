using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class PlayerHealthManager : MonoBehaviour
{

    public static event Action OnPlayerDied;

    public float PlayerMaxHealth {get; private set;} = 0;
    public float PlayerHealth {get; private set;} = 0;

    private PlayerStatsManager statsManager;
    private Rigidbody rb;

    private void Awake()
    {
        statsManager = GetComponent<PlayerStatsManager>();
        rb = GetComponent<Rigidbody>();
    }

    private IEnumerator Start()
    {
        yield return new WaitForSeconds(PlayerDataManager.Instance.GetRecieverLoadDelay);
        // foreach(PlayerStat stat in statsManager.AllPlayerStats)
        // {
        //     if(stat.statType == PlayerStatsType.Toughnesss)
        //     {
        //         PlayerMaxHealth = stat.statValue;
        //     }
        // }
        PlayerHealth = PlayerMaxHealth;
    }

    private void OnEnable()
    {
        PumkinHeadAbilites.OnGivePlayerHealth += AddHealth;
        statsManager.OnPlayerStatChange += PlayerStatChanged;
        Enemy.OnEnemyHit += RemoveHealth;
    }

    private void OnDisable()
    {
        PumkinHeadAbilites.OnGivePlayerHealth -= AddHealth;
        statsManager.OnPlayerStatChange -= PlayerStatChanged;
        Enemy.OnEnemyHit -= RemoveHealth;
    }

    private void PlayerStatChanged(PlayerStat stat)
    {
        if(stat.statType == PlayerStatsType.Toughnesss)
        {
            PlayerMaxHealth = stat.statValue;
        }
    }

    private void AddHealth(float healthToGive)
    {
        if(healthToGive + PlayerHealth >= PlayerMaxHealth)
        {
            PlayerHealth = PlayerMaxHealth;
        }
        else
        {
            PlayerHealth += healthToGive;
        }
        Debug.Log(PlayerHealth);
    }

    private void RemoveHealth(float healthToRemove, Vector3 impactDir)
    {
        if(healthToRemove - PlayerHealth <= 0)
        {
            // TODO: player dies
            OnPlayerDied?.Invoke();
        }
        else
        {
            PlayerHealth -= healthToRemove;
            rb.velocity = impactDir / (PlayerMaxHealth * 0.1f);
        }
    }
}
