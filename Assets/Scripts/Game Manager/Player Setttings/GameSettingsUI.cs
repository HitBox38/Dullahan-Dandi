using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameSettingsUI : MonoBehaviour
{
    private GameSettings gameSettings;

    private void Start()
    {
        gameSettings = PlayerDataManager.Instance.GetComponent<GameSettings>();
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
