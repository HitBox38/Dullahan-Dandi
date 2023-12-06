using UnityEngine;
using System;

public enum TypeOfReward
{
    EssenceShard,
    TrappedFairies,
    GoldCache
}

public class Reward : MonoBehaviour
{
    public event Action OnRewardGiven;
    public static event Action<int> OnRewardGiveGold;
    public static event Action<PlayerStatsType> OnRewardGiveEssence;
    public static event Action<float> OnRewardHeal;
    public static event Action<PlayerStatsType> OnRewardGiveRandomBuff;

    private TypeOfReward rewardType;

    [SerializeField] private Transform essenceShardMenuTransform;
    [SerializeField] private Transform trappedFairiesMenuTransform;
    [SerializeField] private Transform goldCacheMenuTransform;
    [SerializeField] private RectTransform goldCacheButton;
    [SerializeField] private int maxGoldToGive = 100;
    [SerializeField] private int minGoldToGive = 25;

    private Data_Manager _dataManager; // Kirill's Data

    private void OnEnable()
    {
        PlayerInteraction.OnPlayerInteractWithRoomReward += InteractWithReward;
    }

    private void OnDisable()
    {
        PlayerInteraction.OnPlayerInteractWithRoomReward -= InteractWithReward;
    }

    // Start is called before the first frame update
    private void Awake()
    {
        int randReward = UnityEngine.Random.Range(0, 3);
        switch(randReward)
        {
            case 0:
                rewardType = TypeOfReward.EssenceShard;
                break;
            case 1:
                rewardType = TypeOfReward.TrappedFairies;
                break;
            case 2:
                rewardType = TypeOfReward.GoldCache;
                break;
        }
    }

    private void InteractWithReward(bool activated)
    {
        if(!gameObject) return;
        if(activated)
        {
            switch(rewardType)
            {
                case TypeOfReward.EssenceShard:
                    essenceShardMenuTransform.gameObject.SetActive(true);
                    break;
                case TypeOfReward.TrappedFairies:
                    trappedFairiesMenuTransform.gameObject.SetActive(true);
                    break;
                case TypeOfReward.GoldCache:
                    goldCacheMenuTransform.gameObject.SetActive(true);
                    // goldCacheButton.anchoredPosition = goldCacheMenuTransform.GetComponent<RectTransform>().GetRandomPositionInRectTransform(4); NOT WORKING CURRENTLY
                    break;
            }
        }
        else
        {
            essenceShardMenuTransform.gameObject.SetActive(false);
            trappedFairiesMenuTransform.gameObject.SetActive(false);
        }
    }

    public void TakeGold()
    {
        // add gold to player
        int goldToGive = UnityEngine.Random.Range(minGoldToGive, maxGoldToGive + 1);
        OnRewardGiveGold?.Invoke(goldToGive);
        OnRewardGiven?.Invoke();
        Destroy(gameObject);
    }

    public void UseEssence(int typeIndex)
    {
        if(!gameObject || !essenceShardMenuTransform.gameObject.activeInHierarchy) return;
        PlayerStatsType type = PlayerStatsType.Power;
        switch(typeIndex)
        {
            case 0:
                type = PlayerStatsType.Power;
                break;
            case 1:
                type = PlayerStatsType.Nimbleness;
                break;
            case 2:
                type = PlayerStatsType.Wits;
                break;
            case 3:
                type = PlayerStatsType.Toughness;
                break;
        }
        OnRewardGiveEssence?.Invoke(type);
        _dataManager.DataOfRewards(type); // Kirill's Data, need difficulty
        //_dataManager.DataOfRewards(type, difficulty); // Kirill's Data
        OnRewardGiven?.Invoke();
        Destroy(gameObject);
    }

    public void HealToMax()
    {
        if(!gameObject || !trappedFairiesMenuTransform.gameObject.activeInHierarchy) return;
        OnRewardHeal?.Invoke(int.MaxValue);
        OnRewardGiven?.Invoke();
        Destroy(gameObject);
    }

    public void RandomStatBuff()
    {
        int typeIndex = UnityEngine.Random.Range(0, 4);
        PlayerStatsType type = PlayerStatsType.Power;
        switch(typeIndex)
        {
            case 0:
                type = PlayerStatsType.Power;
                break;
            case 1:
                type = PlayerStatsType.Nimbleness;
                break;
            case 2:
                type = PlayerStatsType.Wits;
                break;
            case 3:
                type = PlayerStatsType.Toughness;
                OnRewardHeal?.Invoke(25);
                break;
        }
        OnRewardGiveRandomBuff?.Invoke(type);
        _dataManager.DataOfRewards(type); // Kirill's Data, need difficulty
        //_dataManager.DataOfRewards(type, difficulty); // Kirill's Data
        OnRewardGiven?.Invoke();
        Destroy(gameObject);
    }

}
