using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DamageIndicatorText : MonoBehaviour
{

    [SerializeField] private float lifeTime = 1f;
    private TextMeshPro damageIndicator;
    public void SetNumber(int damage, Vector3 direction)
    {
        damageIndicator = GetComponent<TextMeshPro>();
        damageIndicator.DOColor(Color.clear, lifeTime);
        damageIndicator.text = damage.ToString();
        GetComponent<Rigidbody>().velocity = direction + Vector3.up*2;
        Destroy(gameObject, lifeTime);
    }
}
