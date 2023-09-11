using UnityEngine;
using System;
using TMPro;

public class GameRunsMenu : MonoBehaviour
{
    public static event Action OnPlayerClickReturnToHamlet;

    [SerializeField] private GameObject winMenu;
    [SerializeField] private TextMeshProUGUI statisticsText;

    private void OnEnable()
    {
        // RunsManager.OnPlayerWonRun += EnableWinMenu;
        GameRunStatistics.OnShowStatistics += EnableWinMenu;
    }

    private void OnDisable()
    {
        // RunsManager.OnPlayerWonRun -= EnableWinMenu;
        GameRunStatistics.OnShowStatistics -= EnableWinMenu;
    }

    private void EnableWinMenu(PlayerStatistics statistics)
    {
        winMenu.SetActive(true);
        string statsString = $"Current Bounty -> {statistics.bountyName}\nTime -> {TimerStringFromSeconds(statistics.timeTakenToFinish)}\n" + 
            $"Damage Given -> {statistics.damageGiven}\nDamage Taken -> {statistics.damageTaken}\nEnemies Killed -> {statistics.enemiesKilled}\n" +
            $"Activate Ability Counter -> {statistics.activeUsedAmount}\nCoins Gained -> {statistics.coinsGained}\n" +
            $"Won Run? -> {statistics.didWonRun}";
        statisticsText.text = statsString;
    }

    private string TimerStringFromSeconds(double seconds)
    {
        TimeSpan t = TimeSpan.FromSeconds( seconds );
        if(seconds < 60)
        {
            return string.Format("{0:D2}s", t.Seconds);
        }
        string s = string.Format("{0:D2}m {1:D2}s", 
            t.Minutes, 
            t.Seconds);
        return s;
    }

    public void ReturnToHamletButton()
    {
        SceneController.GamePaused = false;
        OnPlayerClickReturnToHamlet?.Invoke();
    }
}
