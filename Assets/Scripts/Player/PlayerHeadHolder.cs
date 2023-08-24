using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class PlayerHeadHolder : MonoBehaviour
{
    [SerializeField] private Transform headHolderTransform;
    private Head _currentHeldHead;

    public static event Action<Head> OnActivateHeadObject;

    private void Awake()
    {
        HeadStorage.OnHeadEquippedChange += EquipHead;
    }

    private void OnDestroy()
    {
        HeadStorage.OnHeadEquippedChange -= EquipHead;
    }

    private IEnumerator Start()
    {
        yield return new WaitForSeconds(PlayerDataManager.Instance.GetRecieverLoadDelay);
        Head head = PlayerDataManager.Instance.GetComponent<RunsManager>().EquippedHead;
        if(head != null)
        {
            EquipHead(head);
        }
    }

    private void EquipHead(Head head)
    {
        if(_currentHeldHead)
        {
            Destroy(_currentHeldHead.gameObject);
        }
        _currentHeldHead = head;
        head.transform.SetParent(headHolderTransform, false);
        //head.transform.position = headHolderTransform.position;
        head.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        head.gameObject.SetActive(true);
        if(!head.IsHeadEquipped) OnActivateHeadObject?.Invoke(head);
    }
}
