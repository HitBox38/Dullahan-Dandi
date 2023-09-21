using System.Collections;
using UnityEngine;
using System;

public class PlayerHeadHolder : MonoBehaviour
{
    [SerializeField] private Transform headHolderTransform;
    private Head _currentHeldHead;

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
        if(head != null)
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
        if(_currentHeldHead)
        {
            yield return new WaitForEndOfFrame();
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
