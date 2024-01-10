using System.Collections;
using System;
using Newtonsoft.Json;
using UnityEngine;
using System.Collections.Generic;

public class DialogNPC : MonoBehaviour
{
    public static event Action<PlayerStatBuffSO> OnNpcGiveBlessing;
    public static event Action<GameObject> OnNpcGiveHead;
    public static event Action OnPlayerChooseAnswer;
    public static event Action OnNpcLastDialogNode;
    public static event Action<string> DataOfInteractionsNPC; // Kirill's Data

    [SerializeField] private DialogHolderDataSO dialogsDataHolder;
    [SerializeField] private string npcName;
    [SerializeField] private Sprite npcImage;
    [SerializeField] private PlayerStatBuffSO[] npcBlessings;
    [SerializeField] private GameObject npcHeadToGivePrefab;
    [SerializeField] private GameObject npcTalkMark;

    public int DialogIndex { get; private set; } = 0;
    public int AffectionForPlayer { get; private set; } = 0; // How much the NPC likes the player
    public int CurrentBlessingIndex { get; private set; } = 0;
    public bool GaveHead { get; private set; } = false;
    public string GetNpcName => npcName;
    public Sprite GetNpcImage => npcImage;
    public Node GetCurrentNode => _currentNode;
    public DialogData GetCurrentDialog => _currentDialog;
    public bool GetIsInLastNode => lastNode;

    private TextAsset _dialogJson;
    private DialogData _currentDialog;
    private Node _currentNode;
    private bool lastNode = false;
    private bool lastDialog = false;

    private void Awake()
    {
        PlayerDataManager.OnGameLoadedDialogsData += LoadDataToNPC;
        PlayerDataManager.OnGameLoadedNewSceneDialogs += LoadDataToNPC;
    }

    private void OnDestroy()
    {
        PlayerDataManager.OnGameLoadedDialogsData -= LoadDataToNPC;
        PlayerDataManager.OnGameLoadedNewSceneDialogs -= LoadDataToNPC;
    }

    private void LoadDataToNPC(DialogsData data)
    {
        if (_currentNode != null || data == null) return;
        if (data.allPlayerChoices != null)
        {
            foreach (PlayerChoicesData choicesData in data.allPlayerChoices)
            {
                if (choicesData.NpcName == npcName)
                {
                    DialogIndex = choicesData.currentDialogIndex;
                    _currentNode = choicesData.currentNode;
                    lastNode = choicesData.lastNode;
                    GaveHead = choicesData.gaveHead;
                    CurrentBlessingIndex = choicesData.blessingsRecieved;
                }
            }
        }
    }

    private IEnumerator Start()
    {
        yield return new WaitForSeconds(PlayerDataManager.Instance.GetRecieverLoadDelay);
        if (dialogsDataHolder.dialogsJsons.Length != 0)
        {
            CheckForLastDialog(); // check for new one
        }
        else
        {
            Debug.LogError("Couldnt Load from jsons objects");
        }
    }

    private void Update()
    {
        if (_currentNode != null)
        {
            if ((_currentNode.choices.Count <= 0 || _currentNode.choices == null) && !lastNode)
            {
                // Last Node in the dialog move to new dialog
                lastNode = true;
                // save data
                OnNpcLastDialogNode?.Invoke();
                DataOfInteractionsNPC?.Invoke(npcName); // Kirill's Data
                Debug.Log($"{npcName} -> Hit last node!");
            }
        }

        if (!DialogUIManager.IsTalking && !lastNode && !npcTalkMark.activeInHierarchy)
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
        Debug.Log($"{npcName} -> Started Dialog at i = {index}!");
        _dialogJson = dialogsDataHolder.dialogsJsons[index];
        _currentDialog = GetDialogData(_dialogJson.text);
        _currentNode ??= DialogSystem.GetFirstNode(_currentDialog);
        lastNode = false;
    }

    private DialogData GetDialogData(string json)
    {
        DialogData dialogData = JsonConvert.DeserializeObject<DialogData>(json);//JsonUtility.FromJson<DialogData>(json); // moved to newtonsoft
        return dialogData;
    }

    private void CheckForLastDialog()
    {
        if (lastNode && DialogIndex < dialogsDataHolder.dialogsJsons.Length - 1)
        {
            DialogIndex += 1;
            Debug.Log($"{npcName} -> Started New Dialog!");
            InitiateDialogData(DialogIndex);
            _currentNode = DialogSystem.GetFirstNode(_currentDialog);
        }
        else if (DialogIndex >= dialogsDataHolder.dialogsJsons.Length)
        {
            lastDialog = true;
            Debug.Log($"{npcName} -> Hit last dialog!");
        }
        else if (_currentNode == null || _currentDialog == null) InitiateDialogData(DialogIndex); // initiate the old one
    }

    public void PlayerChoose(Choice playerChoice)
    {
        Dictionary<string, Node> dialogsDict = new();
        foreach(Node nodeT in _currentDialog.nodes)
        {
            dialogsDict[nodeT.name] = nodeT;
        }
        //(Node node in _currentDialog.nodes)
        if(dialogsDict.TryGetValue(playerChoice.destination, out Node node))
        {
            if (AffectionForPlayer >= node.metadata.affectionRequired) // playerChoice.destination == node.name && 
            {
                if(!node.metadata.passed) return;
                // pass the node
                node.metadata.passed = true;
                //choice
                _currentNode = node;
                // Add affection based on the affectionToAdd value
                AffectionForPlayer += node.metadata.affectionToAdd;
                // And making sure it never goes below 0 so that it doesnt close all options that require 0 affection
                if (AffectionForPlayer < 0) AffectionForPlayer = 0;

                OnPlayerChooseAnswer?.Invoke();

                // if the next node has an effection required
                if (node.metadata.affectionRequired <= AffectionForPlayer)
                {
                    if (node.metadata.giveBlessing)
                    {
                        if (npcBlessings.Length <= 0) return;
                        OnNpcGiveBlessing?.Invoke(npcBlessings[CurrentBlessingIndex]);
                        if (CurrentBlessingIndex + 1 < npcBlessings.Length)
                        {
                            CurrentBlessingIndex++;
                        }
                    }
                    if (node.metadata.giveHead && npcHeadToGivePrefab != null && !GaveHead)
                    {
                        OnNpcGiveHead?.Invoke(npcHeadToGivePrefab);
                        GaveHead = true;
                    }
                }
            }
        }
        else
        {
            Debug.LogError("COULD NOT REACH THE DESTINATION NODE");
        }
    }
}
