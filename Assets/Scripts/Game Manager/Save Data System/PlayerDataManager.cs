using System.Collections;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;
using System;
using System.Linq;

[System.Serializable]
public class DialogsData
{
    public List<PlayerChoicesData> allPlayerChoices;
    public DialogsData(List<PlayerChoicesData> allChoices)
    {
        allPlayerChoices = allChoices;
    }
}

[System.Serializable]
public class PlayerData
{
    // can have more depending on coinage and battle stuff
    //public List<PlayerChoicesData> allPlayerChoices;
    public List<PlayerStat> allPlayerStats;
    public int loginCount;
    public int scenesMoved;
    public int playerCoins;
    public int bountiesCompleted;
    public int bountiesFailed;
    public List<string> collectedHeads;
    public string equippedHead;
    public PlayerSettings gameSettings;

    public PlayerData(int count) // (List<PlayerChoicesData> allChoices, int count)
    {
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
    [SerializeField] private string saveDialogsFile = "save_l02.sav";
    [SerializeField] private float recieverLoadDelay = .2f;
    
    public float GetRecieverLoadDelay => recieverLoadDelay;

    public SceneController GetSceneController => sc;

    private string pathToDataFile;
    private string pathToDialogsFile;
    private int loginCounter = 0;
    private bool firstLogin = true;
    private SceneController sc;
    private PlayerData savedPlayerData = null;
    private DialogsData savedDialogsData = null;

    public static event Action<PlayerData> OnGameLoadedPlayerData;
    public static event Action<DialogsData> OnGameLoadedDialogsData;
    public static event Action<PlayerData> OnGameLoadedNewSceneData;
    public static event Action<DialogsData> OnGameLoadedNewSceneDialogs;

    public static PlayerDataManager Instance;

    private void Awake()
    {
        if(!Instance)
        {
            DontDestroyOnLoad(gameObject);
            Instance = this;
        }
        else if (Instance != this || Instance.gameObject != gameObject)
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
        RunsManager.OnPlayerWonRun += PlayerCompletedBounty;
        RunsManager.OnPlayerLostRun += PlayerFailedBounty;
        if(sc) sc.OnSceneCounter += SceneCounterChange;
        GameSettings.OnGameSettingsChange += SettingsChanged;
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
        RunsManager.OnPlayerWonRun -= PlayerCompletedBounty;
        RunsManager.OnPlayerLostRun -= PlayerFailedBounty;
        if(sc) sc.OnSceneCounter -= SceneCounterChange;
        GameSettings.OnGameSettingsChange -= SettingsChanged;
    }

    private void PlayerCompletedBounty(BountySO _, bool __)
    {
        if(firstLogin) savedPlayerData.bountiesCompleted = 0;
        savedPlayerData.bountiesCompleted += 1;
        SaveData();
    }
    private void PlayerFailedBounty(BountySO _, bool __)
    {
        if(firstLogin) savedPlayerData.bountiesFailed = 0;
        savedPlayerData.bountiesFailed += 1;
        SaveData();
    }
    private void SceneCounterChange(int count)
    {
        if(savedPlayerData == null) return;
        savedPlayerData.scenesMoved = count;
        SaveData();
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

    private void SettingsChanged(PlayerSettings playerSettings)
    {
        savedPlayerData.gameSettings = playerSettings;
        SaveData();
    }

    private void BetweenScenesLoader(int index)
    {
        if(firstLogin)
        {
            if(savedPlayerData != null)
            {
                firstLogin = false;
                StartCoroutine(LoadedNewSceneDataLoaderDelayed());
                return;
            }
            firstLogin = false;
            return;
        }
        StartCoroutine(LoadedNewSceneDataLoaderDelayed());
    }

    private IEnumerator LoadedNewSceneDataLoaderDelayed()
    {
        yield return new WaitForEndOfFrame();
        Debug.Log("Loading Data between scenes");
        OnGameLoadedNewSceneData?.Invoke(savedPlayerData);
        OnGameLoadedNewSceneDialogs?.Invoke(savedDialogsData);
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

    public void DeleteSaveFile()
    {
        if(File.Exists(pathToDataFile)) File.Delete(pathToDataFile);
        else Debug.LogWarning("No save Data file was found!");
        if(File.Exists(pathToDialogsFile)) File.Delete(pathToDialogsFile);
        else Debug.LogWarning("No save Dialogs file was found!");
    }

    private void Start()
    {
        InitializeData();
    }

    private void InitializeData()
    {
        pathToDataFile = Application.persistentDataPath + "/" + saveDataFolder + "/" + saveDataFile;
        pathToDialogsFile = Application.persistentDataPath + "/" + saveDataFolder + "/" + saveDialogsFile;

        Debug.Log("Save Data Location -> " + pathToDataFile);
        Debug.Log("Save Dialogs Location -> " + pathToDialogsFile);

        if(File.Exists(pathToDataFile) && File.Exists(pathToDialogsFile))
        {
            LoadData();
            LoadDialogsData();
            loginCounter = savedPlayerData.loginCount + 1;
            savedPlayerData.loginCount = loginCounter;
            Debug.Log($"You have started the game {loginCounter} times" );
        }
        else 
        {
            if(!Directory.Exists(Path.GetDirectoryName(pathToDataFile))) Directory.CreateDirectory(Path.GetDirectoryName(pathToDataFile));
            InitializeSaveDataFile();
            InitializeSaveDialogsFile();
        }
    }

    private void InitializeSaveDataFile()
    {
        savedPlayerData = new(0);
        string dataToSave = JsonConvert.SerializeObject(savedPlayerData);
        dataToSave = DecryptionConverterData(dataToSave);
        File.WriteAllText(pathToDataFile, dataToSave);
        Debug.Log("SAVED DATA");
    }

    private void InitializeSaveDialogsFile()
    {
        savedDialogsData = new(new());
        string dialogsToSave = JsonConvert.SerializeObject(savedDialogsData);
        dialogsToSave = DecryptionConverterData(dialogsToSave);
        File.WriteAllText(pathToDialogsFile, dialogsToSave);
        Debug.Log("SAVED DIALOGS");
    }

    private void LoadData()
    {
        string dataToLoad = File.ReadAllText(pathToDataFile);
        dataToLoad = DecryptionConverterData(dataToLoad);
        savedPlayerData = JsonConvert.DeserializeObject<PlayerData>(dataToLoad);
        Debug.Log("LOADED DATA");
        OnGameLoadedPlayerData?.Invoke(savedPlayerData);
    }

    private void LoadDialogsData()
    {
        string dataToLoad = File.ReadAllText(pathToDialogsFile);
        dataToLoad = DecryptionConverterData(dataToLoad);
        savedDialogsData = JsonConvert.DeserializeObject<DialogsData>(dataToLoad);
        Debug.Log("LOADED DIALOGS");
        OnGameLoadedDialogsData?.Invoke(savedDialogsData);
    }

    private void SaveData()
    {
        string dataToSave = JsonConvert.SerializeObject(savedPlayerData);
        dataToSave = DecryptionConverterData(dataToSave);
        File.WriteAllText(pathToDataFile, dataToSave);
        Debug.Log("ADDED DATA TO SAVE");    
    }

    private void SaveDialogs()
    {
        string dialogsToSave = JsonConvert.SerializeObject(savedDialogsData);
        dialogsToSave = DecryptionConverterData(dialogsToSave);
        File.WriteAllText(pathToDialogsFile, dialogsToSave);
        Debug.Log("ADDED DIALOGS TO SAVE");
    }

    private void AddNpcDataToSave()
    {
        List<PlayerChoicesData> newChoices = GetAllChoices();
        Dictionary<string, PlayerChoicesData> existingChoicesMap = new();
        // Populate the dictionary with existing choices for fast access
        foreach (var choice in savedDialogsData.allPlayerChoices)
        {
            existingChoicesMap[choice.NpcName] = choice;
        }
        foreach (var newChoice in newChoices)
        {
            // Update existing choice if NPC names match and the data is different
            if (existingChoicesMap.TryGetValue(newChoice.NpcName, out var existingChoice))
            {
                if (!newChoice.Equals(existingChoice))
                {
                    existingChoicesMap[newChoice.NpcName] = newChoice;
                }
            }
            else
            {
                // Add new choice if it doesn't exist
                existingChoicesMap[newChoice.NpcName] = newChoice;
            }
        }
        // Convert the dictionary back to a list
        savedDialogsData.allPlayerChoices = existingChoicesMap.Values.ToList();
        SaveDialogs();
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

    private void OnApplicationQuit()
    {
        SaveData();
        SaveDialogs();
    }
}
