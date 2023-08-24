using System.Collections;
using System;
using JetBrains.Annotations;
using Newtonsoft.Json;
using UnityEngine;
public class DialogNPC : MonoBehaviour
{
    public static event Action<PlayerStatBuffSO> OnNpcGiveBlessing;
    public static event Action<GameObject> OnNpcGiveHead;
    public static event Action OnPlayerChooseAnswer;

    [SerializeField] private DialogHolderDataSO dialogsDataHolder;
    [SerializeField] private string npcName;
    [SerializeField] private PlayerStatBuffSO[] npcBlessings;
    [SerializeField] private GameObject npcHeadToGivePrefab;
    [SerializeField] private GameObject npcTalkMark;

    public int DialogIndex {get; private set;} = 0;
    public int AffectionForPlayer {get; private set;} = 0; // How much the NPC likes the player
    public int CurrentBlessingIndex {get; private set;} = 0;
    public string GetNpcName => npcName;
    public Node GetCurrentNode => _currentNode;
    public DialogData GetCurrentDialog => _currentDialog;

    private TextAsset _dialogJson;
    private DialogData _currentDialog;
    private Node _currentNode;
    private bool lastNode = false;
    private bool lastDialog = false;

    private void Awake()
    {
        PlayerDataManager.OnGameLoadedPlayerData += LoadDataToNPC;
        PlayerDataManager.OnGameLoadedNewScene += LoadDataToNPC;
    }

    private void OnDestroy()
    {
        PlayerDataManager.OnGameLoadedPlayerData -= LoadDataToNPC;
        PlayerDataManager.OnGameLoadedNewScene -= LoadDataToNPC;
    }

    private void LoadDataToNPC(PlayerData data)
    {
        if(_currentNode != null) return;
        if(data.allPlayerChoices != null)
        {
            foreach(PlayerChoicesData choicesData in data.allPlayerChoices)
            {
                if(choicesData.NpcName == npcName)
                {
                    DialogIndex = choicesData.currentDialogIndex;
                    _currentNode = choicesData.currentNode;
                    CurrentBlessingIndex = choicesData.blessingsRecieved;
                }
            }
        }
    }

    private IEnumerator Start() 
    {
        yield return new WaitForSeconds(PlayerDataManager.Instance.GetRecieverLoadDelay);
        if(dialogsDataHolder.dialogsJsons.Length != 0) 
        {
            InitiateDialogData(DialogIndex);
        }
        else 
        {
            Debug.LogError("Couldnt Load from jsons objects");
        }
    }

    private void Update()
    {
        if(_currentNode != null)
        {
            if(_currentNode.choices.Count <= 0)
            {
                // Last Node in the dialog move to new dialog
                lastNode = true;
            }
            else
            {
                lastNode = false;
            }
        }
        
        if(!DialogUIManager.IsTalking && !lastDialog && !lastNode && !npcTalkMark.activeInHierarchy)
        {
            npcTalkMark.SetActive(true);
        }
        else if (npcTalkMark.activeInHierarchy && (DialogUIManager.IsTalking || (lastDialog && lastNode)))
        {
            npcTalkMark.SetActive(false);
        }
    }

    private void InitiateDialogData(int index) 
    {
        _dialogJson = dialogsDataHolder.dialogsJsons[index];
        _currentDialog = GetDialogData(_dialogJson.text);
        _currentNode ??= DialogSystem.GetFirstNode(_currentDialog);
    }

    private DialogData GetDialogData(string json)
    {
        DialogData dialogData = JsonConvert.DeserializeObject<DialogData>(json);//JsonUtility.FromJson<DialogData>(json); // moved to newtonsoft
        return dialogData;
    }

    public void ApproachNpc() 
    {
        if(lastNode && DialogIndex < dialogsDataHolder.dialogsJsons.Length - 1) 
        {
            DialogIndex++;
            // TODO 
            // 1. make this only on Start so that each time we reset the scene it will be a different dialog
            // 2. create a script that has DontDestroyOnLoad() and has each NPCs DialogIndex stored so we wont lose it as we progress through scenes
            InitiateDialogData(DialogIndex);
        }
        else if (DialogIndex >= dialogsDataHolder.dialogsJsons.Length - 1)
        {
            lastDialog = true;
        }
    }

    public void PlayerChoose(Choice playerChoice) 
    {
        foreach(Node node in _currentDialog.nodes) 
        {
            if(playerChoice.destination == node.name && AffectionForPlayer >= node.affectionRequired) 
            {
                //choice
                _currentNode = node;
                // Add affection based on the affectionToAdd value
                AffectionForPlayer += node.affectionToAdd;
                // And making sure it never goes below 0 so that it doesnt close all options that require 0 affection
                if(AffectionForPlayer < 0) AffectionForPlayer = 0;

                OnPlayerChooseAnswer?.Invoke();

                // if the next node has a buff attached then
                if(node.affectionRequired <= AffectionForPlayer) // maybe need anouther variable but it works for now
                {
                    if(node.giveBlessing)
                    {
                        if(npcBlessings.Length <= 0) return;
                            OnNpcGiveBlessing?.Invoke(npcBlessings[CurrentBlessingIndex]);
                        if(CurrentBlessingIndex + 1 < npcBlessings.Length)
                        {
                            CurrentBlessingIndex++;
                        }
                    }
                    if(node.giveHead && npcHeadToGivePrefab != null)
                    {
                        OnNpcGiveHead?.Invoke(npcHeadToGivePrefab);
                        npcHeadToGivePrefab = null;
                    }
                }
            }
        }
    }
}
