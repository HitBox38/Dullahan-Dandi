using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Data_Log
{
    private string logPath = "";
    private string logFileType = ".sav";
    private string logFileName = "LogFilePlayer_";
    private string logFolderName = "Player_Log_Files";
    //private Data_Player playerToLog = null;



    public string LogPath { get => logPath; set => logPath = value; }
    public string LogFileType { get => logFileType; set => logFileType = value; }
    public string LogFileName { get => logFileName; set => logFileName = value; }
    public string LogFolderName { get => logFolderName; set => logFolderName = value; }
    //public Data_Player PlayerToLog { get => playerToLog; set => playerToLog = value; }
}
