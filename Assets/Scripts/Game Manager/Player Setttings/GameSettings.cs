using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameSettings : MonoBehaviour
{
    [SerializeField] private PlayerSettings playerSettings;

    public bool GetSetAttackOnCursor {get => playerSettings.attackAtCursor; set => playerSettings.attackAtCursor = value; }
    public bool GetSetDashOnCursor { get => playerSettings.dashAtCursor; set => playerSettings.dashAtCursor = value; }
}

[System.Serializable]
public class PlayerSettings
{
    public bool attackAtCursor = true;
    public bool dashAtCursor = false;
}