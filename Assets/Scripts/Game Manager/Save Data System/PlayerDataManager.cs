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
    public int playerCoins;
    public List<string> collectedHeads;
    public string equippedHead;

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
    public bool lastNode;
    public bool gaveHead;
    public int currentDialogIndex;
    public int blessingsRecieved;

    public PlayerChoicesData(string name, Node node, bool last, bool head, int index, int numberOfBlessings)
    {
        NpcName = name;
        currentNode = node;
        lastNode = last;
        gaveHead = head;
        currentDialogIndex = index;
        blessingsRecieved = numberOfBlessings;
    }
}

public class PlayerDataManager : MonoBehaviour
{
    [SerializeField] private bool encrypt = true;
    [SerializeField] private string password = "ENTER RANDOM";
    [SerializeField] private string saveDataFolder = "Saved_Data";
    [SerializeField] private string saveDataFile = "save_l01.sav";
    [SerializeField] private float recieverLoadDelay = .2f;
    
    public float GetRecieverLoadDelay => recieverLoadDelay;

    public SceneController GetSceneController => sc;

    private string path;
    private int loginCounter = 0;
    private bool firstLogin = true;
    private SceneController sc;
    private PlayerData savedPlayerData = null;

    public static event Action<PlayerData> OnGameLoadedPlayerData;
    public static event Action<PlayerData> OnGameLoadedNewScene;

    public static PlayerDataManager Instance;

    private void Awake()
    {
        if(!Instance)
        {
            DontDestroyOnLoad(gameObject);
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
        sc = GetComponent<SceneController>();
    }

    private void OnEnable()
    {
        SceneController.OnSceneMove += BetweenScenesLoader;
        PlayerStatsManager.OnPlayerStatNeedSave += PlayerStatSaveData;
        DialogNPC.OnPlayerChooseAnswer += AddNpcDataToSave;
        PlayerCoinsPocket.OnPlayerCoinsChange += CoinsChange;
        HeadStorage.OnHeadCollectionUpdated += PlayerHeadsCollectionSaveData;
        HeadStorage.OnHeadEquippedChange += HeadEquipChange;
        DialogNPC.OnNpcLastDialogNode += AddNpcDataToSave;
    }

    private void OnDisable()
    {
        SceneController.OnSceneMove -= BetweenScenesLoader;
        PlayerStatsManager.OnPlayerStatNeedSave -= PlayerStatSaveData;
        DialogNPC.OnPlayerChooseAnswer -= AddNpcDataToSave;
        PlayerCoinsPocket.OnPlayerCoinsChange -= CoinsChange;
        HeadStorage.OnHeadCollectionUpdated -= PlayerHeadsCollectionSaveData;
        HeadStorage.OnHeadEquippedChange -= HeadEquipChange;
        DialogNPC.OnNpcLastDialogNode -= AddNpcDataToSave;
    }

    private void HeadEquipChange(Head head)
    {
        savedPlayerData.equippedHead = head.GetHeadName;
        SaveData();
    }

    private void CoinsChange(int value)
    {
        savedPlayerData.playerCoins = value;
        SaveData();
    }

    private void BetweenScenesLoader(int index)
    {
        if(index == 0 && firstLogin) 
        {
            firstLogin = false;
            return;
        }
        StartCoroutine(LoadedNewSceneDataLoaderDelayed());
    }

    private IEnumerator LoadedNewSceneDataLoaderDelayed()
    {
        yield return new WaitForSeconds(.05f);
        Debug.Log("Loading Data between scenes");
        OnGameLoadedNewScene?.Invoke(savedPlayerData);
    }

    private void PlayerStatSaveData(List<PlayerStat> stats)
    {
        Debug.Log("Player Stats Saved!");
        savedPlayerData.allPlayerStats = stats;
        SaveData();
    }

    private void PlayerHeadsCollectionSaveData(List<string> headsCollection)
    {
        Debug.Log("Player Heads Collection Saved!");
        savedPlayerData.collectedHeads = headsCollection;
        SaveData();
    }

    private void DeleteSaveFile()
    {
        if(File.Exists(path)) File.Delete(path);
        else Debug.LogWarning("No save file was found!");
    }

    private void Start()
    {
        InitializeData();
    }

    private void InitializeData()
    {
        path = Application.persistentDataPath + "/" + saveDataFolder + "/" + saveDataFile;

        Debug.Log("Save Data Location -> " + path);

        if(File.Exists(path))
        {
            LoadData();
            loginCounter = savedPlayerData.loginCount + 1;
            savedPlayerData.loginCount = loginCounter;
            Debug.Log($"You have started the game {loginCounter} times" );
        }
        else 
        {
            if(!Directory.Exists(Path.GetDirectoryName(path))) Directory.CreateDirectory(Path.GetDirectoryName(path));
            InitializeSaveDataFile();
        }
    }

    private void InitializeSaveDataFile()
    {
        savedPlayerData = new(new(), loginCounter);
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

    private void SaveData()
    {
        string dataToSave = JsonConvert.SerializeObject(savedPlayerData);
        dataToSave = DecryptionConverterData(dataToSave);
        File.WriteAllText(path, dataToSave);
        Debug.Log("ADDED DATA TO SAVE");    
    }

    private void AddNpcDataToSave()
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
        Debug.Log("Dialogs saved!");
        SaveData();
    }

    private List<PlayerChoicesData> GetAllChoices() // to be changed with npc manager getter
    {
        List<PlayerChoicesData> allChoices = new();

        foreach(DialogNPC npc in FindObjectsOfType<DialogNPC>())
        {
            PlayerChoicesData choiceData = new(npc.GetNpcName, npc.GetCurrentNode, npc.GetIsInLastNode, npc.GaveHead, npc.DialogIndex, npc.CurrentBlessingIndex);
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
