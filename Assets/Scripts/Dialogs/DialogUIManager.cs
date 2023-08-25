using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using DG.Tweening;
using System.Text.RegularExpressions;

public class DialogUIManager : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private GameObject dialogUIParent;
    [SerializeField] private GameObject dialogHud;
    [SerializeField] private Transform dialogChoisesParent;
    [SerializeField] private GameObject dialogChoisePrefab;
    [SerializeField] private TextMeshProUGUI dialogNpcText;
    [SerializeField] private TextMeshProUGUI nameNpcText;

    [Header("Polish")]
    [SerializeField] private float typingSpeedObsolete = 0.04f;
    [SerializeField] private float typingTime = 1.5f;

    public static bool IsTalking {get; private set;} = false;

    private Node _currentNode = null;
    private DialogNPC _currentNpc = null;
    private Coroutine typingCoroutine;
    //private string currentlyViewed = "";

    private void OnEnable() 
    {
        PlayerDialog.OnPlayerNPCInteract += ToggleDialogUI;
        PlayerInteraction.OnPlayerNearInteraction += ToggleDialogHUD;
        DialogChoise.OnPlayerChooseAnswer += SendChoice;
    }

    private void  OnDisable()
    {
        PlayerDialog.OnPlayerNPCInteract -= ToggleDialogUI;
        PlayerInteraction.OnPlayerNearInteraction -= ToggleDialogHUD;
        DialogChoise.OnPlayerChooseAnswer -= SendChoice;
    }
    
    private void SendChoice(Choice choice)
    {
        if(_currentNpc != null && typingCoroutine == null)
        {
            _currentNpc.PlayerChoose(choice);
            RefreshUI();
        }
    }

    private void ToggleDialogUI(DialogNPC npc, bool activated)
    {
        if((dialogUIParent.activeInHierarchy && !activated) || npc == null)
        {
            dialogUIParent.SetActive(false);
            SceneController.GameUI = false;
            _currentNpc = null;
            _currentNode = null;
            IsTalking = false;
            return; 
        } 
        _currentNpc = npc;
        _currentNode = _currentNpc.GetCurrentNode;
        // _currentNpc.ApproachNpc(); - shouldnt be here??
        IsTalking = true;
        dialogUIParent.SetActive(true);
        SceneController.GameUI = true;
        dialogHud.SetActive(false);
        RefreshUI();
    }

    private void ToggleDialogHUD(bool activated)
    {
        if(!dialogHud.activeInHierarchy && activated && !dialogUIParent.activeInHierarchy)
        {
            dialogHud.SetActive(true);
        }
        else if (dialogHud.activeInHierarchy && !activated)
        {
            dialogHud.SetActive(false);
            dialogUIParent.SetActive(false);
            SceneController.GameUI = false;
            _currentNpc = null;
            _currentNode = null;
        }
    }

    private void CreateChoicesButtons()
    {
        // clearing old choises will be moved to somewhere else
        for(int i = 0; i < dialogChoisesParent.childCount; i++) 
        {
            Destroy(dialogChoisesParent.GetChild(i).gameObject);
        }

        foreach(Choice choice in DialogSystem.GetChoices(_currentNode))
        {
            GameObject choiseButton = Instantiate(dialogChoisePrefab, dialogChoisesParent);
            choiseButton.GetComponent<DialogChoise>().SetChoice(choice);
            // Visualize the option not available
            if(_currentNpc.AffectionForPlayer < DialogSystem.GetNextNode(choice, _currentNpc.GetCurrentDialog).affectionRequired)
            {
                choiseButton.GetComponent<DialogChoise>().MarkOutChoice();
            }
        }
    }

    public void RefreshUI()
    {
        if(_currentNpc != null)
        {
            _currentNode = _currentNpc.GetCurrentNode;

            // update ui
            // to be changed with a regulator that makes dialog appear on the go like in all text games nowdays
            dialogNpcText.text = "";
            // typingCoroutine ??= StartCoroutine(DisplayLine(DialogSystem.GetNodeContent(_currentNode)));----> obsolete thanks to DOTween
            dialogNpcText.DOText(RemoveEmptyLines(DialogSystem.GetNodeContent(_currentNode)), typingTime);

            // currentlyViewed = DialogSystem.GetNodeContent(_currentNode);

            nameNpcText.text = _currentNpc.GetNpcName;

            CreateChoicesButtons();
        } 
    }

    private string RemoveEmptyLines(string lines)
    {
        return Regex.Replace(lines, @"^\s*$\n|\r", string.Empty, RegexOptions.Multiline).TrimEnd();
    }
    private IEnumerator DisplayLine(string line)
    {
        dialogNpcText.text = "";
        foreach(char letter in line.ToCharArray())
        {
            if(Input.anyKey)
            {
                dialogNpcText.text = line;
                break;
            }
            dialogNpcText.text += letter;
            yield return new WaitForSeconds(typingSpeedObsolete);
        }

        typingCoroutine = null;
    }
}
