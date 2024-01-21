using System.Collections;
using UnityEngine;
using System;

public class PlayerHealthManager : MonoBehaviour
{
    public static event Action OnPlayerDied;
    public static event Action OnPlayerHit;

    public float PlayerMaxHealth { get; private set; } = 0;
    public float PlayerHealth { get; private set; } = 0;

    private PlayerStatsManager statsManager;
    private PlayerMovement playerMovement;
    private Rigidbody rb;

    [SerializeField] private DamageIndicatorText damageIndicator;

    private void Awake()
    {
        statsManager = GetComponent<PlayerStatsManager>();
        playerMovement = GetComponent<PlayerMovement>();
        rb = GetComponent<Rigidbody>();
    }

    private IEnumerator Start()
    {
        yield return new WaitForSeconds(PlayerDataManager.Instance.GetRecieverLoadDelay);
        PlayerHealth = PlayerMaxHealth;
    }

    private void OnEnable()
    {
        PumkinHeadAbilites.OnGivePlayerHealth += AddHealth;
        Reward.OnRewardHeal += AddHealth;
        statsManager.OnPlayerStatChange += PlayerStatChanged;
        Enemy.OnEnemyHit += RemoveHealth;
        //playerMovement.OnPlayerFallOutOfMap += RemoveHealth;
    }

    private void OnDisable()
    {
        PumkinHeadAbilites.OnGivePlayerHealth -= AddHealth;
        Reward.OnRewardHeal -= AddHealth;
        statsManager.OnPlayerStatChange -= PlayerStatChanged;
        Enemy.OnEnemyHit -= RemoveHealth;
        //playerMovement.OnPlayerFallOutOfMap -= RemoveHealth;
    }

    private void PlayerStatChanged(PlayerStat stat)
    {
        if (stat.statType == PlayerStatsType.Toughness)
        {
            PlayerMaxHealth = stat.StatValue;
        }
    }

    private void AddHealth(float healthToGive)
    {
        if (healthToGive + PlayerHealth >= PlayerMaxHealth)
        {
            PlayerHealth = PlayerMaxHealth;
        }
        else
        {
            PlayerHealth += healthToGive;
        }
    }

    private void RemoveHealth(float healthToRemove, Vector3 impactDir)
    {
        if (playerMovement.IsDashing) return; // TODO: miss effect
        if (PlayerHealth - healthToRemove <= 0)
        {
            // player dies
            OnPlayerDied?.Invoke();
            GetComponentInChildren<MeshRenderer>().enabled = false;
            GetComponent<CapsuleCollider>().enabled = false;
        }
        else
        {
            PlayerHealth -= healthToRemove;
            rb.velocity = impactDir / (PlayerMaxHealth * 0.1f);
            Instantiate(damageIndicator, transform.position + Vector3.up * 1.5f, Quaternion.Euler(30, 45, 0)).SetNumber((int)healthToRemove, Vector3.up);
        }
        OnPlayerHit?.Invoke();
    }
}
