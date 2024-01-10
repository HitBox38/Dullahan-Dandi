using System.Collections;
using UnityEngine;
using System;
using UnityEngine.UI;
using System.Collections.Generic;

public class PlayerHeadHolder : MonoBehaviour
{
    [SerializeField] private Transform headHolderTransform;
    private Head _currentHeldHead;

    [SerializeField] private Image hudHead;
    [SerializeField] private List<Sprite> headImages;

    public static event Action<Head> OnActivateHeadObject;

    private void Awake()
    {
        HeadStorage.OnHeadEquippedChange += EquipHeadEvent;
    }

    private void OnDestroy()
    {
        HeadStorage.OnHeadEquippedChange -= EquipHeadEvent;
    }

    private IEnumerator Start()
    {
        yield return new WaitForSeconds(PlayerDataManager.Instance.GetRecieverLoadDelay);
        Head head = PlayerDataManager.Instance.GetComponent<RunsManager>().EquippedHead;
        if (head != null)
        {
            StartCoroutine(EquipHead(head));
        }
    }

    private void EquipHeadEvent(Head head)
    {
        StartCoroutine(EquipHead(head));
    }

    private IEnumerator EquipHead(Head head)
    {
        yield return new WaitForSeconds(.15f);
        if (_currentHeldHead)
        {
            yield return new WaitForEndOfFrame();
            Destroy(_currentHeldHead.gameObject);
        }
        _currentHeldHead = head;
        head.transform.SetParent(headHolderTransform, false);
        head.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        head.gameObject.SetActive(true);
        Debug.Log(head.GetHeadName);
        hudHead.sprite = getHeadSprite(head.GetHeadName);
        if (!head.IsHeadEquipped) OnActivateHeadObject?.Invoke(head);
    }

    private Sprite getHeadSprite(string headName)
    {
        Debug.Log(headName);
        switch (headName)
        {
            case "Stone Age":
                return headImages[0];
            case "Jack ow' Lantren":
                return headImages[1];
            case "Old Skull":
                return headImages[2];
            default:
                return null;
        }
    }
}
