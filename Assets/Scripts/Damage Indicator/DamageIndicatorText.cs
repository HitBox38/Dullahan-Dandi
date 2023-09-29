using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DamageIndicatorText : MonoBehaviour
{
    [SerializeField] private float lifeTime = 1f;
    public void SetNumber(int damage, Vector3 direction)
    {
        GetComponent<TextMeshPro>().text = damage.ToString();
        GetComponent<Rigidbody>().velocity = direction;
        Destroy(gameObject, lifeTime);
    }
}
