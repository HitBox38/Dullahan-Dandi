using System.Collections;
using UnityEngine;
using TMPro;
using DG.Tweening;
using UnityEngine.UI;

public class DialogUIManager : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private GameObject dialogUIParent;
    [SerializeField] private Transform dialogChoisesParent;
    [SerializeField] private GameObject dialogChoisePrefab;
    [SerializeField] private TextMeshProUGUI dialogNpcText;
    [SerializeField] private TextMeshProUGUI nameNpcText;
    [SerializeField] private ScrollRect npcTextScrollRect;
    [SerializeField] private Image npcImage;

    [Header("Polish")]
    [SerializeField] private float typingTime = 1.5f;

    public static bool IsTalking { get; private set; } = false;

    private Node _currentNode = null;
    private DialogNPC _currentNpc = null;
    private Coroutine typingCoroutine;
    //private string currentlyViewed = "";
    private Tweener textTweener = null;
    private void OnEnable()
    {
        PlayerDialog.OnPlayerNPCInteract += ToggleDialogUI;
        // PlayerInteraction.OnPlayerNearInteraction += ToggleDialogHUD;
        DialogChoise.OnPlayerChooseAnswer += SendChoice;
    }

    private void OnDisable()
    {
        PlayerDialog.OnPlayerNPCInteract -= ToggleDialogUI;
        // PlayerInteraction.OnPlayerNearInteraction -= ToggleDialogHUD;
        DialogChoise.OnPlayerChooseAnswer -= SendChoice;
    }

    private void SendChoice(Choice choice)
    {
        if (_currentNpc != null && !textTweener.IsPlaying())
        {
            _currentNpc.PlayerChoose(choice);
            RefreshUI();
        }
    }

    private void ToggleDialogUI(DialogNPC npc, bool activated)
    {
        if ((dialogUIParent.activeInHierarchy && !activated) || npc == null)
        {
            dialogUIParent.SetActive(false);
            _currentNpc = null;
            _currentNode = null;
            IsTalking = false;
            return;
        }
        if (dialogUIParent.activeInHierarchy || _currentNpc != null) return;
        _currentNpc = npc;
        _currentNode = _currentNpc.GetCurrentNode;
        IsTalking = true;
        dialogUIParent.SetActive(true);
        RefreshUI();
    }

    private IEnumerator CreateChoicesButtons()
    {
        yield return new WaitForSeconds(1);
        foreach (Choice choice in DialogSystem.GetChoices(_currentNode))
        {
            GameObject choiseButton = Instantiate(dialogChoisePrefab, dialogChoisesParent);
            choiseButton.GetComponent<DialogChoise>().SetChoice(choice);
            // Visualize the option not available
            if (_currentNpc.AffectionForPlayer < DialogSystem.GetNextNode(choice, _currentNpc.GetCurrentDialog).affectionRequired)
            {
                choiseButton.GetComponent<DialogChoise>().MarkOutChoice();
            }
        }
    }

    private void ClearChoicesButtons()
    {
        // clearing old choises will be moved to somewhere else
        for (int i = 0; i < dialogChoisesParent.childCount; i++)
        {
            Destroy(dialogChoisesParent.GetChild(i).gameObject);
        }
    }

    private IEnumerator WaitForPlayerInputToDisplayText(string[] nodeContent)
    {
        ClearChoicesButtons();
        string additive = "";
        dialogNpcText.text = "";

        yield return new WaitForSeconds(.5f);
        if (nodeContent.Length > 1)
        {
            additive = "";
            dialogNpcText.text = "";
            for (int i = 0; i < nodeContent.Length; i++)
            {
                if (i == 0)
                {
                    additive = nodeContent[i];
                    // continue;
                }
                if (i < nodeContent.Length)
                {
                    additive += '\n' + "...";
                    textTweener = dialogNpcText.DOText(additive, typingTime * additive.Length);
                    bool skipped2 = false;
                    textTweener.OnUpdate(() => { if (InputManager.AnyKey && !skipped2) { textTweener.Complete(); skipped2 = true; } });
                    while (textTweener.IsActive())
                    {
                        // if(!textTweener.IsActive()) break;
                        npcTextScrollRect.verticalNormalizedPosition = 0;
                        yield return new WaitForSeconds(.1f);
                    }
                }
                yield return StartCoroutine(WaitForAnyKey());
                dialogNpcText.text = "";
                additive = nodeContent[i];
                textTweener = dialogNpcText.DOText(additive, typingTime * additive.Length);
                bool skipped = false;
                textTweener.OnUpdate(() => { if (InputManager.AnyKey && !skipped) { textTweener.Complete(); skipped = true; } });
                while (textTweener.IsActive())
                {
                    // if(!textTweener.IsActive()) break;
                    npcTextScrollRect.verticalNormalizedPosition = 0;
                    yield return new WaitForSeconds(.1f);
                }
            }
        }
        else if (nodeContent.Length == 1)
        {
            additive = nodeContent[0];
            textTweener = dialogNpcText.DOText(additive, typingTime * additive.Length);
            bool skipped = false;
            textTweener.OnUpdate(() => { if (InputManager.AnyKey && !skipped) { textTweener.Complete(); skipped = true; } });
            while (textTweener.IsActive())
            {
                // if(!textTweener.IsActive()) break;
                npcTextScrollRect.verticalNormalizedPosition = 0;
                yield return new WaitForSeconds(.1f); // wait for input
            }
        }
        if (dialogChoisesParent.childCount <= 0) StartCoroutine(CreateChoicesButtons());
    }

    private IEnumerator WaitForAnyKey()
    {
        bool pressed = false;
        yield return new WaitForSeconds(.66f);
        while (!pressed)
        {
            if (InputManager.AnyKey) pressed = true;
            yield return new WaitForEndOfFrame();
        }
    }

    private void RefreshUI()
    {
        if (_currentNpc != null)
        {
            _currentNode = _currentNpc.GetCurrentNode;

            // update ui
            // to be changed with a regulator that makes dialog appear on the go like in all text games nowdays
            dialogNpcText.text = "...";

            string[] entireNodeContent = DialogSystem.GetNodeContent(_currentNode);
            // Debug.Log(entireNodeContent.Length);
            // if(entireNodeContent.Length > 0) dialogNpcText.DOText(entireNodeContent[0], typingTime);

            nameNpcText.text = _currentNpc.GetNpcName;

            npcImage.sprite = _currentNpc.GetNpcImage;

            if (textTweener == null || !textTweener.IsActive()) StartCoroutine(WaitForPlayerInputToDisplayText(entireNodeContent));
            //if(textTweener != null && !textTweener.IsActive()) StartCoroutine(WaitForPlayerInputToDisplayText(entireNodeContent));
        }
    }
}
