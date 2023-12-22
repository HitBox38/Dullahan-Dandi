using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameSettings : MonoBehaviour
{
    public static event Action<PlayerSettings> OnGameSettingsChange;

    [SerializeField] private PlayerSettings playerSettings;

    public PlayerSettings GetPlayerSettings => playerSettings;

    public bool GetSetAttackOnCursor 
    { 
        private get => playerSettings.attackAtCursor; set 
        { 
            if(playerSettings.attackAtCursor != value) 
            {
                playerSettings.attackAtCursor = value;
                OnGameSettingsChange?.Invoke(playerSettings);
            }
        } 
    }
    
    public bool GetSetDashOnCursor
    { 
        private get => playerSettings.dashAtCursor; set 
        { 
            if(playerSettings.dashAtCursor != value) 
            {
                playerSettings.dashAtCursor = value;
                OnGameSettingsChange?.Invoke(playerSettings);
            }
        } 
    }
    public float GetSetMasterVolume
    { 
        private get => playerSettings.masterVolume; set 
        { 
            if(playerSettings.masterVolume != value) 
            {
                playerSettings.masterVolume = value;
                OnGameSettingsChange?.Invoke(playerSettings);
            }
        } 
    }

    private void OnEnable()
    {
        PlayerDataManager.OnGameLoadedPlayerData += PlayerLoadedData;
    }

    private void OnDisable()
    {
        PlayerDataManager.OnGameLoadedPlayerData -= PlayerLoadedData;
    }

    private void PlayerLoadedData(PlayerData data)
    {
        playerSettings = data.gameSettings;
        OnGameSettingsChange?.Invoke(playerSettings);
    }
}

[System.Serializable]
public class PlayerSettings
{
    public bool attackAtCursor = true;
    public bool dashAtCursor = false;
    [Range(0.0f, 1.0f)] public float masterVolume = 0.4f;
}