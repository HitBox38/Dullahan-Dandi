using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

public class BountyBoardUI : MonoBehaviour
{
    public static event Action<BountySO> OnPlayerChooseBounty;

    [SerializeField] private Transform[] bountiesParents;
    [SerializeField] private Transform[] modifierParents;
    [SerializeField] private GameObject modifierBlockPrefab;
    [SerializeField] private GameObject boardParent;
    [SerializeField] private GameObject contentParent;
    [SerializeField] private BountyBoard bountyBoard;
    [Header("First Time Mark")]
    [SerializeField] private GameObject markObject;

    private Dictionary<int, BountySO> bountyMap = new();

    // Start is called before the first frame update
    private IEnumerator Start()
    {
        yield return new WaitForSeconds(PlayerDataManager.Instance.GetRecieverLoadDelay + .33f);
        UpdateBoardUI();
    }

    private void UpdateBoardUI()
    {
        for (int i = 0; i < bountiesParents.Length; i++)
        {
            // because there should always be 3 bounties to see so they share the index
            foreach (BountyModifierSO modifier in bountyBoard.bountiesToShow[i].bountyModifiers)
            {
                GameObject modBlock = Instantiate(modifierBlockPrefab, modifierParents[i]);
                modBlock.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = modifier.modifierName;
                modBlock.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = modifier.modifierDescription;
            }
            bountiesParents[i].GetChild(2).GetChild(0).GetComponent<TextMeshProUGUI>().text = bountyBoard.bountiesToShow[i].target;
            bountiesParents[i].GetChild(0).GetChild(1).GetChild(0).GetComponent<TextMeshProUGUI>().text = HuntDifficultyText(bountyBoard.bountiesToShow[i].huntDifficulty);
            bountiesParents[i].GetChild(0).GetChild(1).GetChild(1).GetChild(0).GetComponent<TextMeshProUGUI>().text = bountyBoard.bountiesToShow[i].bountyName;
            bountiesParents[i].GetChild(2).GetChild(1).GetComponent<TextMeshProUGUI>().text = bountyBoard.bountiesToShow[i].coinsReward.ToString();
            // TODO: Move description to tooltip ⬇
            // bountiesParents[i].GetChild(2).GetComponent<TextMeshProUGUI>().text = bountyBoard.bountiesToShow[i].bountyDescription;

            bountyMap.Add(i, bountyBoard.bountiesToShow[i]);
        }
    }

    private void OnEnable()
    {
        PlayerInteraction.OnPlayerInteractWithBountyBoard += ToggleBoardGUI;
    }

    private void OnDisable()
    {
        PlayerInteraction.OnPlayerInteractWithBountyBoard -= ToggleBoardGUI;
    }

    private void ToggleBoardGUI(bool activated)
    {
        if (activated)
        {
            boardParent.SetActive(true);
            if (markObject.activeInHierarchy) markObject.SetActive(false);
        }
        else
        {
            // deactivate
            boardParent.SetActive(false);
        }
    }

    public void ChooseBounty(int index)
    {
        OnPlayerChooseBounty?.Invoke(bountyMap[index]);
        ToggleBoardGUI(false);
        // Debug.Log(bountyMap[index].name);
    }

    public string HuntDifficultyText(int huntDifficulty)
    {
        switch (huntDifficulty)
        {
            case 0:
                return "Novice";
            case 1:
                return "Adept";
            case 2:
                return "Expert";
            case 3:
                return "Master";
            default:
                Debug.LogError("Hunt Difficulty not existing: " + huntDifficulty);
                return "fail";
        }
    }
}
