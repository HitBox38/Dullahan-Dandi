using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System;

public class PauseMenu : MonoBehaviour
{
    public static event Action OnGameRestart;

    [SerializeField] private GameObject pauseMenuParent;

    private bool isMenuActive = false;

    private void OnEnable()
    {
        InputManager.OnPauseGameInput += TogglePauseMenu;
    }

    private void OnDisable()
    {
        InputManager.OnPauseGameInput -= TogglePauseMenu;
    }

    private void TogglePauseMenu()
    {
        if(isMenuActive)
        {
            isMenuActive = false;
            SceneController.GamePaused = false;
            pauseMenuParent.SetActive(false);
        }
        else
        {
            isMenuActive = true;
            SceneController.GamePaused = true;
            pauseMenuParent.SetActive(true);
        }
    }

    public void RestartGame()
    {
        SceneController.GamePaused = false;
        OnGameRestart?.Invoke();
    }

    public void ResetGame()
    {
        SceneController.GamePaused = false;
        PlayerDataManager.Instance.DeleteSaveFile();
        Destroy(PlayerDataManager.Instance.gameObject);
        PlayerDataManager.Instance = null;
        SceneManager.LoadScene(0);
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
