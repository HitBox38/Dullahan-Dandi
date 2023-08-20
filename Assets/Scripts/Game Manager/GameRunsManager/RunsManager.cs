using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class RunsManager : MonoBehaviour
{
    public static event Action<List<PlayerStatsType>, float> OnModifierForPlayer;
    public static event Action<List<EnemyStatType>, float> OnModifierForEnemy;

    public static event Action OnPlayerWonRun;

    private SceneController sc;
    private BountySO _currentBounty = null;

    public bool IsPlayerInRun {get; private set;} = false;

    // Start is called before the first frame update
    private void Awake()
    {
        sc = GetComponent<SceneController>();
    }

    private void OnEnable()
    {
        SceneController.OnSceneMove += SceneMoved;
    }

    private void OnDisable()
    {
        SceneController.OnSceneMove -= SceneMoved;
    }

    private void Update()
    {
        if(FindObjectsOfType<Enemy>().Length <= 0 && IsPlayerInRun)
        {
            OnPlayerWonRun?.Invoke();
            IsPlayerInRun = false;
        }
    }

    private void SceneMoved(int index)
    {
        if(index == sc.GetGameRunsSceneIndex)
        {
            StartCoroutine(StartMods());
            IsPlayerInRun = true;
        }
        else
        {
            IsPlayerInRun = false;
        }
    }

    private IEnumerator StartMods()
    {
        yield return new WaitForSeconds(PlayerDataManager.Instance.GetRecieverLoadDelay * 2);
        _currentBounty = sc.GetCurrentBounty;
        foreach(BountyModifierSO modifier in _currentBounty.bountyModifiers)
        {
            if(modifier.modifierEffects.playerModifierStatTypes.Count > 0)
                OnModifierForPlayer?.Invoke(modifier.modifierEffects.playerModifierStatTypes, modifier.modifierVariable);
            if(modifier.modifierEffects.enemyModifierStatTypes.Count > 0)
                OnModifierForEnemy?.Invoke(modifier.modifierEffects.enemyModifierStatTypes, modifier.modifierVariable);
            // TODO: stats apply to the enemies spawner manager which Norman said he will do will be added later
        }
    }
}
