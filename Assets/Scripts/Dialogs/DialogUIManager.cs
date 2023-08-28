using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using DG.Tweening;
using UnityEngine.UI;

public class DialogUIManager : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private GameObject dialogUIParent;
    [SerializeField] private GameObject dialogHud;
    [SerializeField] private Transform dialogChoisesParent;
    [SerializeField] private GameObject dialogChoisePrefab;
    [SerializeField] private TextMeshProUGUI dialogNpcText;
    [SerializeField] private TextMeshProUGUI nameNpcText;
    [SerializeField] private ScrollRect npcTextScrollRect;

    [Header("Polish")]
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

    private IEnumerator CreateChoicesButtons()
    {
        yield return new WaitForSeconds(1);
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

    private void ClearChoicesButtons()
    {
        // clearing old choises will be moved to somewhere else
        for(int i = 0; i < dialogChoisesParent.childCount; i++) 
        {
            Destroy(dialogChoisesParent.GetChild(i).gameObject);
        }
    }

    private IEnumerator WaitForPlayerInputToDisplayText(string[] nodeContent)
    {
        ClearChoicesButtons();
        string additive = "...";
        dialogNpcText.text = "";
        yield return new WaitForSeconds(.5f);
        if(nodeContent.Length > 1)
        {
            additive = "";
            for(int i = 0; i < nodeContent.Length; i++)
            {
                if(i == 0)
                {
                    additive = nodeContent[i];
                    continue;
                }
                if(i < nodeContent.Length)
                {
                    additive += '\n' + "...";
                    dialogNpcText.DOText(additive, typingTime * additive.Length);
                }
                while(!InputManager.AnyKey)
                {
                    yield return new WaitForEndOfFrame(); // wait for input
                }
                // additive += '\n' + nodeContent[i];
                yield return new WaitForSeconds(.25f);
                dialogNpcText.text = "";
                yield return new WaitForSeconds(.25f);
                additive = nodeContent[i];
                dialogNpcText.DOText(additive, typingTime * additive.Length);
                yield return new WaitForSeconds(.5f);
                npcTextScrollRect.verticalNormalizedPosition = 0;
                yield return new WaitForSeconds(typingTime * additive.Length - .5f);
            }            
        }
        else if(nodeContent.Length > 0)
        {
            additive = nodeContent[0];
            dialogNpcText.DOText(additive, typingTime * additive.Length);
            yield return new WaitForSeconds(.5f);
            npcTextScrollRect.verticalNormalizedPosition = 0;
            yield return new WaitForSeconds(typingTime * additive.Length - .5f);
        }
        StartCoroutine(CreateChoicesButtons());
    }   

    public void RefreshUI()
    {
        if(_currentNpc != null)
        {
            _currentNode = _currentNpc.GetCurrentNode;

            // update ui
            // to be changed with a regulator that makes dialog appear on the go like in all text games nowdays
            dialogNpcText.text = "...";

            string[] entireNodeContent = DialogSystem.GetNodeContent(_currentNode);
            // Debug.Log(entireNodeContent.Length);
            // if(entireNodeContent.Length > 0) dialogNpcText.DOText(entireNodeContent[0], typingTime);

            nameNpcText.text = _currentNpc.GetNpcName;

            StartCoroutine(WaitForPlayerInputToDisplayText(entireNodeContent));
        } 
    }

}
