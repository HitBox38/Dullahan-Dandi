using UnityEngine;
using UnityEngine.SceneManagement;
using System;

public class PauseMenu : MonoBehaviour
{
    public static event Action OnGameRestart;

    [SerializeField] private GameObject pauseMenuParent;

    private bool isMenuActive = false;
    private SceneController sc;

    private void OnEnable()
    {
        InputManager.OnPauseGameInput += TogglePauseMenu;
    }

    private void OnDisable()
    {
        InputManager.OnPauseGameInput -= TogglePauseMenu;
    }

    private void Start()
    {
        sc = PlayerDataManager.Instance.GetComponent<SceneController>();
    }

    private void TogglePauseMenu()
    {
        if(SceneController.GameUI) return;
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
        if(sc.GetCurrentSceneIndex == sc.GetHamletSceneIndex) return;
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
