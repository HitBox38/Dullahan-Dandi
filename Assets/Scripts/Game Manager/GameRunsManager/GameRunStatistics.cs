using UnityEngine;
using System;
using System.Diagnostics;

public class PlayerStatistics
{
    public string bountyName = "";
    public double timeTakenToFinish = 0;
    public int damageTaken = 0;
    public int damageGiven = 0;
    public int enemiesKilled = 0;
    public int activeUsedAmount = 0;
    public int coinsGained = 0;
    public bool didWonRun = false;
}

public class GameRunStatistics : MonoBehaviour
{
    public static event Action<PlayerStatistics> OnShowStatistics;
    private PlayerStatistics statistics = new();
    private Stopwatch timer = new();
    private bool collectData = false;

    private Data_Manager _dataManager; // Kirill's Data
    private void OnEnable()
    {
        RunsManager.OnRunStart += StartTimer;
        RunsManager.OnPlayerWonRun += PlayerWonLost;
        RunsManager.OnPlayerLostRun += PlayerWonLost;
        PlayerAttack.OnEnemyHit += PlayerGaveDamage;
        Enemy.OnEnemyHit += EnemyGaveDamage;
        Enemy.OnEnemyDied += EnemyDied;
        HeadAbilityBase.OnHeadUsed += HeadUsed;
        Reward.OnRewardGiveGold += PlayerGetCoinsFromRunsRewards;
    }
    private void OnDisable()
    {
        RunsManager.OnRunStart -= StartTimer;
        RunsManager.OnPlayerWonRun -= PlayerWonLost;
        RunsManager.OnPlayerLostRun -= PlayerWonLost;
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
    private void PlayerWonLost(BountySO bountySO, bool wonRun)
    {
        _dataManager.DataOfHuntsWinRate(wonRun); // Kirill's Data , need difficulty
        //_dataManager.DataOfHuntsWinRate(wonRun, difficulty); // Kirill's Data
        timer.Stop();
        collectData = false;
        statistics.timeTakenToFinish = timer.Elapsed.TotalSeconds;
        statistics.bountyName = bountySO.bountyName;
        if(wonRun) statistics.coinsGained += bountySO.coinsReward;
        statistics.didWonRun = wonRun;
        OnShowStatistics?.Invoke(statistics);
        SceneController.GamePaused = true;
        statistics = new();
        timer = new();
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
        if(!collectData) return;
        statistics.coinsGained += amount;
    }
}
