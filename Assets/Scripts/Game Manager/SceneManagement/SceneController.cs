using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using DG.Tweening;


public class SceneController : MonoBehaviour
{
    [SerializeField] private int hamletSceneIndex = 0;
    [SerializeField] private int gameRunsSceneIndex = 1;

    [SerializeField] private Image curtainImage;
    [SerializeField] private float curtainTime = 1;

    private int _currentSceneIndex = 0;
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

    private void OnEnable()
    {
        SceneManager.activeSceneChanged += SceneMoved;
        BountyBoardUI.OnPlayerChooseBounty += MoveToBattleScene;
        GameRunsMenu.OnPlayerClickReturnToHamlet += MoveToHamletScene;
        PlayerHealthManager.OnPlayerDied += PlayerDied;
    }

    private void OnDisable()
    {
        SceneManager.activeSceneChanged -= SceneMoved;
        BountyBoardUI.OnPlayerChooseBounty -= MoveToBattleScene;
        GameRunsMenu.OnPlayerClickReturnToHamlet -= MoveToHamletScene;
        PlayerHealthManager.OnPlayerDied -= PlayerDied;
    }

    private void MoveToBattleScene(BountySO bounty)
    {
        if(gameRunsSceneIndex != _currentSceneIndex)
        {
            _currentBounty = bounty;
            _currentSceneIndex = gameRunsSceneIndex;
            StartCoroutine(LoadSceneDelayed(.2f));
        }
    }

    private IEnumerator LoadSceneDelayed(float time)
    {
        curtainImage.DOColor(Color.black, time);
        yield return new WaitForSeconds(time);
        GameUI = false;
        SceneManager.LoadScene(_currentSceneIndex);
    }

    private void MoveToHamletScene()
    {
        if(hamletSceneIndex != _currentSceneIndex)
        {
            _currentSceneIndex = hamletSceneIndex;
            StartCoroutine(LoadSceneDelayed(.2f));
        }
    }

    private void SceneMoved(Scene from, Scene to)
    {
        _sceneCounter++;
        OnSceneMove?.Invoke(_currentSceneIndex);
        // do curtain
        curtainImage.DOColor(Color.clear, curtainTime);
    }

    private void PlayerDied()
    {
        MoveToHamletScene();
    }
}
