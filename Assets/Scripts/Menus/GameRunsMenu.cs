using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class GameRunsMenu : MonoBehaviour
{
    public static event Action OnPlayerClickReturnToHamlet;

    [SerializeField] private GameObject winMenu;

    private void OnEnable()
    {
        RunsManager.OnPlayerWonRun += EnableWinMenu;
    }

    private void OnDisable()
    {
        RunsManager.OnPlayerWonRun -= EnableWinMenu;
    }

    private void EnableWinMenu(int _)
    {
        if (winMenu != null) winMenu.SetActive(true);
    }

    public void ReturnToHamletButton()
    {
        OnPlayerClickReturnToHamlet?.Invoke();
    }
}
