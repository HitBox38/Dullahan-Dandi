using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameSettingsUI : MonoBehaviour
{
    private GameSettings gameSettings;

    [SerializeField] private Toggle dashOnCursorToggle;
    [SerializeField] private Toggle attackOnCursorToggle;
    [SerializeField] private Slider masterVolumeSlider;

    private void Start()
    {
        gameSettings = PlayerDataManager.Instance.GetComponent<GameSettings>();
        dashOnCursorToggle.isOn = gameSettings.GetPlayerSettings.dashAtCursor;
        attackOnCursorToggle.isOn = gameSettings.GetPlayerSettings.attackAtCursor;
        masterVolumeSlider.value = gameSettings.GetPlayerSettings.masterVolume;
    }

    public void SetAttackOnCursor(Toggle toggle)
    {
        gameSettings.GetSetAttackOnCursor = toggle.isOn;
    }

    public void SetDashOnCursor(Toggle toggle)
    {
        gameSettings.GetSetDashOnCursor = toggle.isOn;
    }

    public void SetVolume(Slider slider)
    {
        gameSettings.GetSetMasterVolume = slider.value;
    }
}
