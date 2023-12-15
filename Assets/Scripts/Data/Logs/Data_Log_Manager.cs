using Newtonsoft.Json;
using System;
using System.IO;
using UnityEngine;

public class Data_Log_Manager : MonoBehaviour
{
    public Data_Player _playerInLogManager;
    public Data_Log _logInManager;

    private int index;
    private string t_Path;

    public static event Action<int> DataLogIndex;

    private void OnEnable()
    {
        Data_Manager.SaveLog += SaveLog;
        Data_Manager.InitializeData += InitializeData;
    }
    private void OnDisable()
    {
        Data_Manager.SaveLog -= SaveLog;
        Data_Manager.InitializeData -= InitializeData;
    }
    private void InitializeData()
    {
        FindFirstFreeLogIndex();
        CreateLog();
        DataLogIndex?.Invoke(index);
        SaveLog(_playerInLogManager);
    }
    private void UpdateLogPath(int index)
    {
        int i = index;
        _logInManager.LogPath = Application.persistentDataPath + "/" + _logInManager.LogFolderName + "/" + _logInManager.LogFileName + i + _logInManager.LogFileType;
        t_Path = _logInManager.LogPath;
    }
    private void FindFirstFreeLogIndex()
    {
        int i = 0;
        UpdateLogPath(i);
        while (File.Exists(_logInManager.LogPath))
        {
            Debug.Log("Existing Log Location -> " + _logInManager.LogPath);
            if (IsLogEmpty(i))
            {
                Debug.Log("Existing Log is EMPTY and will be REWRITTEN -> " + _logInManager.LogPath);
                break;
            }
            Debug.Log("Existing Log is FULL new one will be created instead -> " + _logInManager.LogPath);
            ++i;
            UpdateLogPath(i);
        }
        index = i;
    }
    private void CreateLog()
    {
        if (!Directory.Exists(Path.GetDirectoryName(_logInManager.LogPath))) Directory.CreateDirectory(Path.GetDirectoryName(_logInManager.LogPath));

        Data_Player data = new Data_Player();
        _playerInLogManager = data;
        string dataToSave = JsonConvert.SerializeObject(_playerInLogManager);
        File.WriteAllText(_logInManager.LogPath, dataToSave);
        Debug.Log("CREATED NEW LOG");
        Debug.Log("Save Log Location -> " + _logInManager.LogPath);
    }
    private void SaveLog(Data_Player data)
    {
        _playerInLogManager = data;
        string dataToSave = JsonConvert.SerializeObject(_playerInLogManager);
        File.WriteAllText(t_Path, dataToSave);
        Debug.Log("SAVED DATA TO LOG -> " + t_Path);
    }
    public Data_Player LoadLog()
    {
        Data_Player data;
        string path = $"{Application.persistentDataPath}/{_logInManager.LogFolderName}/{_logInManager.LogFileName + _playerInLogManager.LogIndex + _logInManager.LogFileType}";
        Debug.Log("Load Log Location -> " + path);
        string dataToLoad = File.ReadAllText(path);
        data = JsonConvert.DeserializeObject<Data_Player>(dataToLoad);
        return data;
    }
    public bool IsLogEmpty(int i)
    {
        string path = $"{Application.persistentDataPath}/{_logInManager.LogFolderName}/{_logInManager.LogFileName + i + _logInManager.LogFileType}";

        string dataToLoad = File.ReadAllText(path);

        Data_Player data = JsonConvert.DeserializeObject<Data_Player>(dataToLoad);

        if (data == null)
        {
            Debug.Log("EMPTY No.2");
            return true;
        }
        else if (data.TimeGameTotal == 0.0)
        {
            Debug.Log("EMPTY No.3");
            return true;
        }
        else return false;
    }
    private void OnApplicationQuit()
    {
        Debug.Log("Before EXIT - " + _playerInLogManager.HuntsTimeTotal[1]);
        SaveLog(_playerInLogManager);
        Debug.Log("Logger Quit");
    }
}
