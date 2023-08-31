using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Diagnostics;

public class PlayerStatistics
{
    public string bountyName= "";
    public double timeTakenToFinish = 0;
    public int damageTaken = 0;
    public int damageGiven = 0;
    public int enemiesKilled = 0;
    public int activeUsedAmount = 0;
    public int coinsGained = 0;
}

public class GameRunStatistics : MonoBehaviour
{
    public static event Action<PlayerStatistics> OnShowStatistics;
    private PlayerStatistics statistics = new();
    private Stopwatch timer = new();
    private bool collectData = false;
    private void OnEnable()
    {
        RunsManager.OnRunStart += StartTimer;
        RunsManager.OnPlayerWonRun += PlayerWon;
        PlayerAttack.OnEnemyHit += PlayerGaveDamage;
        Enemy.OnEnemyHit += EnemyGaveDamage;
        Enemy.OnEnemyDied += EnemyDied;
        HeadAbilityBase.OnHeadUsed += HeadUsed;
        Reward.OnRewardGiveGold += PlayerGetCoinsFromRunsRewards;
    }
    private void OnDisable()
    {
        RunsManager.OnRunStart -= StartTimer;
        RunsManager.OnPlayerWonRun -= PlayerWon;
        PlayerAttack.OnEnemyHit -= PlayerGaveDamage;
        Enemy.OnEnemyHit -= EnemyGaveDamage;
        Enemy.OnEnemyDied -= EnemyDied;
        HeadAbilityBase.OnHeadUsed -= HeadUsed;
        Reward.OnRewardGiveGold -= PlayerGetCoinsFromRunsRewards;
    }
    private void StartTimer()
    {
        timer.Start();
        collectData = true;
    }
    private void PlayerWon(BountySO bountySO)
    {
        timer.Stop();
        collectData = false;
        statistics.timeTakenToFinish = timer.Elapsed.TotalSeconds;
        statistics.bountyName = bountySO.bountyName;
        statistics.coinsGained += bountySO.coinsReward;
        OnShowStatistics?.Invoke(statistics);
    }
    private void PlayerGaveDamage(Enemy _, float damage, Vector3 __, Transform ___)
    {
        if(!collectData) return;
        statistics.damageGiven += Mathf.RoundToInt(damage);
    }
    private void EnemyGaveDamage(float damage, Vector3 _)
    {
        if(!collectData) return;
        statistics.damageTaken += Mathf.RoundToInt(damage);
    }
    private void EnemyDied()
    {
        if(!collectData) return;
        statistics.enemiesKilled++;
    }
    private void HeadUsed()
    {
        if(!collectData) return;
        statistics.activeUsedAmount++;
    }
    private void PlayerGetCoinsFromRunsRewards(int amount)
    {
        statistics.coinsGained += amount;
    }
}
