using System.Collections;
using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using DG.Tweening;

public class SceneController : MonoBehaviour
{
    [SerializeField] private int hamletSceneIndex = 0;
    [SerializeField] private int gameRunsSceneIndex = 1;

    [SerializeField] private Image curtainImage;
    [SerializeField] private Image loadingBarImage;
    [SerializeField] private GameObject LoadingScreenParent;
    [SerializeField] private float curtainTime = 1;
    
    private int _currentSceneIndex = 1;
    private int _sceneCounter = 0;
    private BountySO _currentBounty = null;

    public static event Action<int> OnSceneMove;
    public static bool GameUI = false;
    public static bool GamePaused = false;
    
    public int GetCurrentSceneCounter => _sceneCounter;
    public int GetCurrentSceneIndex => _currentSceneIndex;
    public int GetHamletSceneIndex => hamletSceneIndex;
    public int GetGameRunsSceneIndex => gameRunsSceneIndex;
    public BountySO GetCurrentBounty => _currentBounty;
    public event Action<int> OnSceneCounter;

    // Kirill's Data
    public static event Action DataStartHuntTime; // Kirill's Data
    public static event Action DataEndHuntTime; // Kirill's Data
    public static event Action<int> DataOfDifficulty; // Kirill's Data
    // ******************************************

    private void OnEnable()
    {
        SceneManager.activeSceneChanged += SceneMoved;
        //BountyBoardUI.OnPlayerChooseBounty += MoveToBattleScene;
        RunesPortal.OnPlayerEnterPortal += MoveToBattleScene;
        GameRunsMenu.OnPlayerClickReturnToHamlet += MoveToHamletScene;
        PlayerDataManager.OnGameLoadedPlayerData += LoadSceneCounter;
        
    }

    private void OnDisable()
    {
        SceneManager.activeSceneChanged -= SceneMoved;
        //BountyBoardUI.OnPlayerChooseBounty -= MoveToBattleScene;
        RunesPortal.OnPlayerEnterPortal -= MoveToBattleScene;
        GameRunsMenu.OnPlayerClickReturnToHamlet -= MoveToHamletScene;
        PlayerDataManager.OnGameLoadedPlayerData -= LoadSceneCounter;
    }

    private void LoadSceneCounter(PlayerData data)
    {
        _sceneCounter = data.scenesMoved - 1;
    }

    private void MoveToBattleScene(BountySO bounty)
    {
        if(gameRunsSceneIndex != _currentSceneIndex)
        {
            _currentBounty = bounty;
            _currentSceneIndex = gameRunsSceneIndex;
            DataStartHuntTime?.Invoke(); // Kirill's Data
            DataOfDifficulty?.Invoke(bounty.huntDifficulty);
            StartCoroutine(LoadSceneDelayed(.2f));
        }
    }

    private IEnumerator LoadSceneDelayed(float time)
    {
        curtainImage.DOColor(Color.black, time);
        yield return new WaitForSeconds(time);
        GameUI = false;
        // SceneManager.LoadScene(_currentSceneIndex);
        StartCoroutine(LoadSceneAsync());
    }

    private IEnumerator LoadSceneAsync()
    {
        // Ensure the _currentSceneIndex is valid
        if (_currentSceneIndex < 0 || _currentSceneIndex >= SceneManager.sceneCountInBuildSettings)
        {
            Debug.LogError("Invalid scene index: " + _currentSceneIndex);
            yield break;
        }

        AsyncOperation operation = SceneManager.LoadSceneAsync(_currentSceneIndex);
        operation.allowSceneActivation = false;  // Prevent the scene from activating until it's fully loaded
        LoadingScreenParent.SetActive(true);
        GamePaused = true;
        while(!operation.isDone)
        {
            yield return new WaitForEndOfFrame();  // Wait for the end of the frame to ensure we're on the main thread
            float progressAmount = Mathf.Clamp01(operation.progress / .9f);
            // Update UI in the main thread
            loadingBarImage.fillAmount = progressAmount;
            if (operation.progress >= 0.9f)  // Scene has loaded, but is waiting for activation
            {
                operation.allowSceneActivation = true;  // Allow the scene to activate
            }
            yield return null;
        }
        GamePaused = false;
        LoadingScreenParent.SetActive(false);
    }

    private void MoveToHamletScene()
    {
        if(hamletSceneIndex != _currentSceneIndex)
        {
            _currentSceneIndex = hamletSceneIndex;
            DataEndHuntTime?.Invoke(); // Kirill's Data
            StartCoroutine(LoadSceneDelayed(.2f));
        }
    }

    private void SceneMoved(Scene from, Scene to)
    {
        _sceneCounter++;
        OnSceneCounter?.Invoke(_sceneCounter);
        OnSceneMove?.Invoke(_currentSceneIndex);
        // do curtain
        curtainImage.DOColor(Color.clear, curtainTime);
    }
}
