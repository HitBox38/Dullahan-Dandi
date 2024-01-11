using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class HeadStorageUI : MonoBehaviour
{
    public event Action<string> OnHeadSelected;

    [SerializeField] private HeadStorage headStorage;
    [Header("Heads Display")]
    [SerializeField] private Transform collectionParent;
    [SerializeField] private GameObject headDisplayButtonPrefab;
    [Header("Head Info")]
    [SerializeField] private TextMeshProUGUI headInfoContentText;
    [SerializeField] private TextMeshProUGUI headInfoHeaderText;
    [Header("Head Selection")]
    [SerializeField] private Button selectHeadButton;

    [Header("First Time Mark")]
    [SerializeField] private GameObject markObject;

    private IEnumerator Start()
    {
        yield return new WaitForSeconds(PlayerDataManager.Instance.GetRecieverLoadDelay + .25f);
        StartCoroutine(UpdateButtonsDelayed());
    }

    private void OnEnable()
    {
        PlayerInteraction.OnPlayerInteractWithHeadStorage += ToggleGUI;
        HeadStorage.OnHeadCollectionUpdated += UpdateButtons;
    }

    private void OnDisable()
    {
        PlayerInteraction.OnPlayerInteractWithHeadStorage -= ToggleGUI;
        HeadStorage.OnHeadCollectionUpdated -= UpdateButtons;
        UnlistenToButtons();
    }

    // private void HeadSelected(GameObject buttonObject)
    // {
    //     // OnHeadSelected?.Invoke(buttonObject.GetComponentInChildren<TextMeshProUGUI>().text);
    //     foreach(Head head in headStorage.CollectedHeadsSpawned)
    //     {

    //     }
    // }

    private void HeadSelectedToView(Head head)
    {
        HeadAbilityBase hab = head.GetComponent<HeadAbilityBase>();
        headInfoHeaderText.text = head.GetHeadName;
        headInfoContentText.text = "•" + head.GetHeadDescription + "\n\n•" + hab.GetActiveAbilityDescription + "\n\n•" + hab.GetPassiveAbilityDescription;
        selectHeadButton.onClick.RemoveAllListeners();
        selectHeadButton.onClick.AddListener(() => HeadSelected(head));
    }

    private void HeadSelected(Head head)
    {
        if(head == null) return;
        if(PlayerDataManager.Instance.GetComponent<RunsManager>().EquippedHead != null)
        {
            Head currentHead = PlayerDataManager.Instance.GetComponent<RunsManager>().EquippedHead;
            if(head.GetHeadName != currentHead.GetHeadName)
            {
                currentHead.transform.SetParent(null);
                currentHead.gameObject.SetActive(true);
                Destroy(currentHead.gameObject);
                OnHeadSelected?.Invoke(head.GetHeadName);
                selectHeadButton.onClick.RemoveAllListeners();
                StartCoroutine(UpdateButtonsDelayed());
            }
        }
        else
        {
            OnHeadSelected?.Invoke(head.GetHeadName);
            selectHeadButton.onClick.RemoveAllListeners();
            StartCoroutine(UpdateButtonsDelayed());
        }
        ToggleGUI(false);
    }

    private void UpdateButtons(List<string> _)
    {
        StartCoroutine(UpdateButtonsDelayed());
    }

    private IEnumerator UpdateButtonsDelayed()
    {
        yield return new WaitForSeconds(.4f);
        InstantiateHeadButtons();
    }

    private void InstantiateHeadButtons()
    {
        for(int i = 0; i < collectionParent.childCount; i++)
        {
            Destroy(collectionParent.GetChild(i).gameObject);
        }
        foreach(Head head in headStorage.CollectedHeadsSpawned)
        {
            GameObject temp = Instantiate(headDisplayButtonPrefab, collectionParent);
            // add image for each head
            temp.GetComponentInChildren<TextMeshProUGUI>().text = head.GetHeadName;
            temp.transform.GetChild(1).GetComponent<Image>().sprite = head.GetHeadImage;
            temp.GetComponent<Button>().onClick.AddListener(() => HeadSelectedToView(head));
        }
    }

    private void UnlistenToButtons()
    {
        foreach(Button headButton in transform.GetComponentsInChildren<Button>())
        {
            headButton.onClick.RemoveAllListeners();
        }
    }

    private void ToggleGUI(bool activate)
    {
        if(activate)
        {
            StartCoroutine(SetActiveDelayed());
            if(markObject.activeInHierarchy) markObject.SetActive(false);
        }
        else 
        {
            transform.GetChild(0).gameObject.SetActive(false);
        }
    }

    private IEnumerator SetActiveDelayed()
    {
        yield return new WaitForSeconds(.1f);
        transform.GetChild(0).gameObject.SetActive(true);
    }
}
