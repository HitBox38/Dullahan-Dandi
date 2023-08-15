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

    private PlayerData SavedPlayerData = null;

    public static event Action<PlayerData> OnGameLoadedPlayerData;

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
    // TODO 
    // saving between scenes
    private void OnApplicationQuit()
    {
        SaveData();
    }

    private void SaveData()
    {
        PlayerData data = new(GetAllChoices(), loginCounter);
        string dataToSave = JsonConvert.SerializeObject(data);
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
        string newData = "";
        for(int i = 0; i < data.Length; i++)
        {
            newData += (char)(data[i] ^ password[i % password.Length]);
        }
        return newData;
    }
}
