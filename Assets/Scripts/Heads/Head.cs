using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class Head : MonoBehaviour
{
    public event Action<bool> OnHeadUseActive;

    [SerializeField] private string headName;
    [SerializeField] private string headDescription;
    [SerializeField] private HeadAbilityBase abilities;
    
    public string GetHeadName => headName;
    public string GetHeadDescription => headDescription;
    public HeadAbilityBase GetHeadAbilities => abilities;
    public bool IsHeadEquipped {get; private set;} = false;

    private void OnEnable()
    {
        InputManager.OnHeadUseInput += UseActiveAbility;
        HeadStorage.OnHeadEquippedChange += EquipHeadChange;
        PlayerHeadHolder.OnActivateHeadObject += EquipHeadChange;
    }

    private void OnDisable()
    {
        InputManager.OnHeadUseInput -= UseActiveAbility;
        HeadStorage.OnHeadEquippedChange -= EquipHeadChange;
        PlayerHeadHolder.OnActivateHeadObject -= EquipHeadChange;
    }

    private IEnumerator Start()
    {
        yield return new WaitForSeconds(PlayerDataManager.Instance.GetRecieverLoadDelay);
        // if(transform.parent.parent.TryGetComponent<PlayerMovement>(out _)) IsHeadEquipped = true;
        if(!IsHeadEquipped) gameObject.SetActive(false);
    }

    private void EquipHeadChange(Head head)
    {
        if(head == this)
        {
            if(!IsHeadEquipped)
            {
                IsHeadEquipped = true;
            }
            // TODO: maybe something that says already equipped head..
        }
    }

    private void UseActiveAbility(bool releasedButton)
    {
        if(IsHeadEquipped)
        {
            OnHeadUseActive?.Invoke(releasedButton);
        }
    }
}
