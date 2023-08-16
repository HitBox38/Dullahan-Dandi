using System.Collections;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;
using System;

[System.Serializable]
public class PlayerData
{
    // can have more depending on coinage and battle stuff
    public List<PlayerChoicesData> allPlayerChoices;
    public List<PlayerStat> allPlayerStats;

    public int loginCount;

    public PlayerData(List<PlayerChoicesData> allChoices, List<PlayerStat> stats, int count)
    {
        allPlayerChoices = allChoices;
        allPlayerStats = stats;
        loginCount = count;
    }
}
[System.Serializable]
public class PlayerChoicesData
{
    public string NpcName;
    public Node currentNode;
    public int currentDialogIndex;

    public PlayerChoicesData(string name, Node node, int index)
    {
        NpcName = name;
        currentNode = node;
        currentDialogIndex = index;
    }
}

public class PlayerDataManager : MonoBehaviour
{
    [SerializeField] private bool encrypt = true;
    [SerializeField] private string password = "ENTER RANDOM";
    [SerializeField] private string saveDataFolder = "Saved_Data";
    [SerializeField] private string saveDataFile = "save_l01.sav";

    private string path;
    private int loginCounter = 0;

    private PlayerData savedPlayerData = null;

    public static event Action<PlayerData> OnGameLoadedPlayerData;

    public static PlayerDataManager Instance;

    private void OnEnable()
    {
        SceneController.OnSceneMove += BetweenScenesLoader;
    }

    private void OnDisable()
    {
        SceneController.OnSceneMove -= BetweenScenesLoader;
    }

    private void BetweenScenesLoader(int index)
    {
        //if(File.Exists(path) && index >= 1) AddDataToSave();
        if(File.Exists(path) && index >= 1) LoadData();
    }

    private void BeforeSceneMoveSaveData()
    {
        AddDataToSave();
    }

    private void DeleteSaveFile()
    {
        if(File.Exists(path)) File.Delete(path);
        else Debug.LogWarning("No save file was found!");
    }

    private void Start()
    {
        if(!Instance)
        {
            DontDestroyOnLoad(gameObject);
            Instance = this;
        }
        else 
        {
            Destroy(gameObject);
        }

        path = Application.persistentDataPath + "/" + saveDataFolder + "/" + saveDataFile;

        Debug.Log("Save Data Location -> " + path);

        if(File.Exists(path))
        {
            LoadData();
            loginCounter = savedPlayerData.loginCount + 1;
            Debug.Log($"You have started the game {loginCounter} times" );
        }
        else 
        {
            if(!Directory.Exists(Path.GetDirectoryName(path))) Directory.CreateDirectory(Path.GetDirectoryName(path));
            SaveData();
        }
    }

    // saving between scenes
    // private void Update()
    // {
    //     if(SceneManager.GetActiveScene().buildIndex != previousSceneIndex)
    //     {
    //         previousSceneIndex = SceneManager.GetActiveScene().buildIndex;
    //         AddDataToSave();
    //     }
    // }

    private void OnApplicationQuit()
    {
        AddDataToSave();
    }

    private void SaveData()
    {
        savedPlayerData = new(GetAllChoices(), GetPlayerStats(), loginCounter);
        string dataToSave = JsonConvert.SerializeObject(savedPlayerData);
        dataToSave = DecryptionConverterData(dataToSave);
        File.WriteAllText(path, dataToSave);
        Debug.Log("SAVED DATA");
    }

    private void LoadData()
    {
        string dataToLoad = File.ReadAllText(path);
        dataToLoad = DecryptionConverterData(dataToLoad);
        savedPlayerData = JsonConvert.DeserializeObject<PlayerData>(dataToLoad);
        Debug.Log("LOADED DATA");
        OnGameLoadedPlayerData?.Invoke(savedPlayerData);
    }

    private void AddDataToSave()
    {
        List<PlayerChoicesData> toAdd = GetAllChoices();
        for(int i = 0; i < toAdd.Count; i++)
        {
            PlayerChoicesData newChoiceData = toAdd[i];
            for (int j = 0; j < savedPlayerData.allPlayerChoices.Count; j++)
            {
                PlayerChoicesData oldChoiceData = savedPlayerData.allPlayerChoices[j];
                if(newChoiceData.NpcName == oldChoiceData.NpcName)
                {
                    if(newChoiceData != oldChoiceData)
                    {
                        savedPlayerData.allPlayerChoices[j] = newChoiceData;
                    }
                }
            }
            if(savedPlayerData.allPlayerChoices.Contains(newChoiceData))
            {
                toAdd.Remove(newChoiceData);
            }
        }
        savedPlayerData.allPlayerChoices.AddRange(toAdd);
        // add more as neccacery
        savedPlayerData.allPlayerStats = GetPlayerStats();
        string dataToSave = JsonConvert.SerializeObject(savedPlayerData);
        dataToSave = DecryptionConverterData(dataToSave);
        File.WriteAllText(path, dataToSave);
        Debug.Log("ADDED DATA TO SAVE");
    }

    private List<PlayerChoicesData> GetAllChoices()
    {
        List<PlayerChoicesData> allChoices = new();

        foreach(DialogNPC npc in FindObjectsOfType<DialogNPC>())
        {
            PlayerChoicesData choiceData = new(npc.GetNpcName, npc.GetCurrentNode, npc.DialogIndex);
            allChoices.Add(choiceData);
        }
        return allChoices;
    }

    private List<PlayerStat> GetPlayerStats()
    {
        PlayerStatsManager statsManager = FindObjectOfType<PlayerStatsManager>();
        return statsManager.AllPlayerStats;
    }

    private string DecryptionConverterData(string data)
    {
        if(!encrypt) return data;
        string newData = "";
        for(int i = 0; i < data.Length; i++)
        {
            newData += (char)(data[i] ^ password[i % password.Length]);
        }
        return newData;
    }
}
