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
    private IEnumerator Start()
    {
        yield return new WaitForSeconds(PlayerDataManager.Instance.GetRecieverLoadDelay + .25f);
        InstantiateHeadButtons();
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

    private void HeadSelected(GameObject buttonObject)
    {
        OnHeadSelected?.Invoke(buttonObject.GetComponentInChildren<TextMeshProUGUI>().text);
    }

    private void UpdateButtons(List<string> _)
    {
        InstantiateHeadButtons();
    }

    private void InstantiateHeadButtons()
    {
        foreach(Head head in headStorage.CollectedHeadsSpawned)
        {
            GameObject temp = Instantiate(headDisplayButtonPrefab, collectionParent);
            // add image for each head
            temp.GetComponentInChildren<TextMeshProUGUI>().text = head.GetHeadName;
            temp.GetComponent<Button>().onClick.AddListener(() => HeadSelected(temp));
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
            transform.GetChild(0).gameObject.SetActive(true);
        }
        else 
        {
            transform.GetChild(0).gameObject.SetActive(false);
        }
    }
}
