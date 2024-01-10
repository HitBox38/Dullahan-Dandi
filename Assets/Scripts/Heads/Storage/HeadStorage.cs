using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Unity.VisualScripting;

public class HeadStorage : MonoBehaviour
{
    public static event Action<List<string>> OnHeadCollectionUpdated;

    public static event Action<Head> OnHeadEquippedChange;

    public List<Head> CollectedHeadsSpawned { get; private set; } = new();

    [SerializeField] private List<GameObject> collectedHeadsPrefabs = new();
    [SerializeField] private HeadStorageUI storageUI;
    [SerializeField] private bool giveAllHeads = false;

    private SceneController sc;
    private List<string> collectedHeads = new();

    private IEnumerator Start()
    {
        sc = PlayerDataManager.Instance.GetComponent<SceneController>();
        yield return new WaitForSeconds(PlayerDataManager.Instance.GetRecieverLoadDelay);
        // if in hamlet load the heads
        if (sc.GetCurrentSceneIndex == sc.GetHamletSceneIndex)
        {
            StartCoroutine(UpdateHeadsList(""));
        }
        // give statue head
        if (!collectedHeads.Contains(collectedHeadsPrefabs[0].GetComponent<Head>().GetHeadName))
        {
            Head statueHead = Instantiate(collectedHeadsPrefabs[0], transform).GetComponent<Head>();
            CollectedHeadsSpawned.Add(statueHead);
            collectedHeads.Add(statueHead.GetHeadName);
            OnHeadCollectionUpdated?.Invoke(collectedHeads);
        }
        //#if UNITY_EDITOR
        if (giveAllHeads)
        {
            foreach (GameObject headPrefab in collectedHeadsPrefabs)
            {
                // if(collectedHeads.Contains(headPrefab.GetComponent<Head>().GetHeadName)) yield break;
                Head head = Instantiate(headPrefab, transform).GetComponent<Head>();
                CollectedHeadsSpawned.Add(head);
                collectedHeads.Add(head.GetHeadName);
                OnHeadCollectionUpdated?.Invoke(collectedHeads);
            }
        }
        //#endif
    }

    private void OnEnable()
    {
        PlayerDataManager.OnGameLoadedPlayerData += AddHeadsFromData;
        PlayerDataManager.OnGameLoadedNewSceneData += AddHeadsFromData;
        DialogNPC.OnNpcGiveHead += AddHeadToCollection;
        storageUI.OnHeadSelected += EquipHead;
    }

    private void OnDisable()
    {
        PlayerDataManager.OnGameLoadedPlayerData -= AddHeadsFromData;
        PlayerDataManager.OnGameLoadedNewSceneData -= AddHeadsFromData;
        DialogNPC.OnNpcGiveHead -= AddHeadToCollection;
        storageUI.OnHeadSelected -= EquipHead;
    }

    private void AddHeadToCollection(GameObject headObject)
    {
        // foreach(GameObject headPrefab in collectedHeadsPrefabs)
        // {
        //     if(headObject == headPrefab)
        //     {
        //         Head h = Instantiate(headPrefab, transform).GetComponent<Head>();
        //         CollectedHeadsSpawned.Add(h);
        //     }
        // }
        Head head = Instantiate(headObject, transform).GetComponent<Head>();
        CollectedHeadsSpawned.Add(head);
        collectedHeads.Add(head.GetHeadName);
        OnHeadCollectionUpdated?.Invoke(collectedHeads);
    }

    private void AddHeadsFromData(PlayerData data)
    {
        if (data.collectedHeads == null || data.collectedHeads.Count <= 0) return;
        foreach (string headName in data.collectedHeads)
        {
            bool didHead = false;
            foreach (string collectedHeadName in collectedHeads)
            {
                if (headName == collectedHeadName)
                {
                    didHead = true;
                }
            }
            if (!didHead) collectedHeads.Add(headName);
        }
    }

    private void EquipHead(string headName)
    {
        foreach (Head head in CollectedHeadsSpawned)
        {
            if (head.GetHeadName == headName)
            {
                // equip the head
                OnHeadEquippedChange?.Invoke(head);
                break;
            }
        }
        StartCoroutine(UpdateHeadsList(headName));
    }

    private IEnumerator UpdateHeadsList(string equippedHead)
    {
        yield return new WaitForSeconds(.25f);
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).gameObject.SetActive(true);
            Destroy(transform.GetChild(i).gameObject);
        }
        CollectedHeadsSpawned.Clear();
        foreach (string headName in collectedHeads)
        {
            foreach (GameObject headPrefab in collectedHeadsPrefabs)
            {
                if (headPrefab.GetComponent<Head>().GetHeadName == headName && headName != equippedHead)
                {
                    // Instantiate(headPrefab, transform);
                    CollectedHeadsSpawned.Add(Instantiate(headPrefab, transform).GetComponent<Head>());
                }
            }
        }
        foreach (Head head in CollectedHeadsSpawned)
        {
            head.gameObject.SetActive(false);
        }
    }
}
