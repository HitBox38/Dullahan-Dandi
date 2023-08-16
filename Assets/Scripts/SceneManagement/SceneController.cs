using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class SceneController : MonoBehaviour
{
    
    private int _currentSceneIndex = 0;
    private int activeScenesAmount = 0;

    public static event Action<int> OnSceneMove;

    public int GetCurrentSceneIndex => _currentSceneIndex;

    private void OnEnable()
    {
        SceneManager.activeSceneChanged += SceneMoved;
    }

    private void OnDisable()
    {
        SceneManager.activeSceneChanged -= SceneMoved;
    }

    private void SceneMoved(Scene from, Scene to)
    {
        OnSceneMove?.Invoke(_currentSceneIndex);
    }

    void Awake()
    {
        activeScenesAmount = SceneManager.sceneCount;
    }

    private void MoveSceneAdditive(int moveIndexAdditive)
    {
        if(moveIndexAdditive + _currentSceneIndex < activeScenesAmount)
        {
            _currentSceneIndex += moveIndexAdditive;
            Debug.Log($"The scene index is {_currentSceneIndex}");
            SceneManager.LoadScene(_currentSceneIndex);
        }
    }

    private void MoveScene(int index)
    {
        if(index != _currentSceneIndex && index < activeScenesAmount)
        {
            _currentSceneIndex = index;
            Debug.Log($"The scene index is {_currentSceneIndex}");
            SceneManager.LoadScene(_currentSceneIndex);
        }
    }
}
