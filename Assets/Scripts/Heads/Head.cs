using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class Head : MonoBehaviour
{
    public event Action OnHeadEquipped;

    [SerializeField] private string headName;
    [SerializeField] private string headDescription;
    [SerializeField] private HeadAbilityBase abilities;
    
    private void Awake()
    {

    }

    public bool IsHeadEquipped {get; private set;} = false;

    private void EquipHead()
    {
        if(!IsHeadEquipped)
        {
            IsHeadEquipped = true;
            OnHeadEquipped?.Invoke();
        }
    }

}
