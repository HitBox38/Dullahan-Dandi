using System.Collections;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.SceneManagement;
using System;

[System.Serializable]
public class PlayerData
{
    // can have more depending on coinage and battle stuff
    public List<PlayerChoicesData> allPlayerChoices;
    public int loginCount;

    public PlayerData(List<PlayerChoicesData> allChoices, int count)
    {
        allPlayerChoices = allChoices;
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

    //private int previousSceneIndex = 0;

    private PlayerData SavedPlayerData = null;

    public static event Action<PlayerData> OnGameLoadedPlayerData;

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
        AddDataToSave();
    }

    private void Start()
    {
        DontDestroyOnLoad(gameObject);

        path = Application.persistentDataPath + "/" + saveDataFolder + "/" + saveDataFile;

        Debug.Log("Save Data Location -> " + path);

        if(File.Exists(path))
        {
            LoadData();
            loginCounter = SavedPlayerData.loginCount + 1;
            Debug.Log($"You have started the game {loginCounter} times" );
        }
        else 
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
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
        SavedPlayerData = new(GetAllChoices(), loginCounter);
        string dataToSave = JsonConvert.SerializeObject(SavedPlayerData);
        dataToSave = DecryptionConverterData(dataToSave);
        File.WriteAllText(path, dataToSave);
        Debug.Log("SAVED DATA");
    }

    private void LoadData()
    {
        string dataToLoad = File.ReadAllText(path);
        dataToLoad = DecryptionConverterData(dataToLoad);
        SavedPlayerData = JsonConvert.DeserializeObject<PlayerData>(dataToLoad);
        Debug.Log("LOADED DATA");
        OnGameLoadedPlayerData?.Invoke(SavedPlayerData);
    }

    private void AddDataToSave()
    {
        List<PlayerChoicesData> toAdd = GetAllChoices();
        for(int i = 0; i < toAdd.Count; i++)
        {
            PlayerChoicesData newChoiceData = toAdd[i];
            for (int j = 0; j < SavedPlayerData.allPlayerChoices.Count; j++)
            {
                PlayerChoicesData oldChoiceData = SavedPlayerData.allPlayerChoices[j];
                if(newChoiceData.NpcName == oldChoiceData.NpcName)
                {
                    if(newChoiceData != oldChoiceData)
                    {
                        SavedPlayerData.allPlayerChoices[j] = newChoiceData;
                    }
                }
            }
            if(SavedPlayerData.allPlayerChoices.Contains(newChoiceData))
            {
                toAdd.Remove(newChoiceData);
            }
        }
        SavedPlayerData.allPlayerChoices.AddRange(toAdd);
        // add more as neccacery
        string dataToSave = JsonConvert.SerializeObject(SavedPlayerData);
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
