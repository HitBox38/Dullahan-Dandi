using System.Collections;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;
using System;
using TMPro;
using UnityEngine.SceneManagement;

public class Data_Logger : MonoBehaviour
{
    private string logPath;
    private string logFileName = "LogFilePlayer_0.sav";
    private string logFolderName = "Player_Log_Files";
    private Data_Player logData = null;


    public void DataSaveToLog()
    {
        
    }

    /*public void SaveData()
    {
        string path = $"{Application.persistentDataPath}/{saveFolderName}/{saveFileName}";
        // makes sure that if a player chosses a blank name when wining or losing it will still write his score but if there is a name it findes it from both input fields
        HallOfFamePlayerData data = new HallOfFamePlayerData(playerName.text == "" ? (winPlayerName.text == "" ? playerName.text : winPlayerName.text) : playerName.text, scoreM.Score, livesM.Lives > 0);
        if (File.Exists(path))
        {
            LoadData();
        }
        else
        {
            _HOF = new HallOfFameData();
        }
        _HOF.AddToListHOF(data);
        Directory.CreateDirectory(Path.GetDirectoryName(path));

        string dataToSave = JsonConvert.SerializeObject(_HOF, Formatting.Indented);

        if (encryptData)
        {
            dataToSave = EncryptDecrypt(dataToSave);
        }

        File.WriteAllText(path, dataToSave);
    }
    */

    /*public void LoadData()
    {
        string path = $"{Application.persistentDataPath}/{saveFolderName}/{saveFileName}";

        string dataToLoad = File.ReadAllText(path);

        if (encryptData)
        {
            dataToLoad = EncryptDecrypt(dataToLoad);
        }

        _HOF = JsonConvert.DeserializeObject<HallOfFameData>(dataToLoad);
    }
    */

    private void Start()
    {
        InitializeData();
    }

    private void InitializeData()
    {
        logPath = Application.persistentDataPath + "/" + logFolderName + "/" + logFileName + 0;

        Debug.Log("Save Log Location -> " + logPath);

        if (File.Exists(logPath))
        {
            int i = 0;
            while (File.Exists(logPath))
            {
                ++i;
                logPath = Application.persistentDataPath + "/" + logFolderName + "/" + logFileName + i;
                Debug.Log("Save Log Location -> " + logPath);
            }
            logData.LogIndex = i;  ///////////////////////////////////////////////////////////////////////
        }
        else
        {
            if (!Directory.Exists(Path.GetDirectoryName(logPath))) Directory.CreateDirectory(Path.GetDirectoryName(logPath));
            InitializeLogFile();
        }

        
    }

    private void InitializeLogFile()
    {
        logData = new();
        logData.LogIndex = 0; //////////////////////////////////////////////////////////////
        string dataToSave = JsonConvert.SerializeObject(logData);
        File.WriteAllText(logPath, dataToSave);
        Debug.Log("SAVED LOG");
    }

    private void SaveLog()
    {
        string dataToSave = JsonConvert.SerializeObject(logData);
        File.WriteAllText(logPath, dataToSave);
        Debug.Log("ADDED DATA TO SAVE");
    }

    public int ReturnNextLogIndex()
    {
        string path = $"{Application.persistentDataPath}/{logFolderName}/{logFileName}";

        string dataToLoad = File.ReadAllText(path);

        Data_Player data = JsonConvert.DeserializeObject<Data_Player>(dataToLoad);

        return ++data.LogIndex;
    }

    private void OnApplicationQuit()
    {
        SaveLog();
    }
}
