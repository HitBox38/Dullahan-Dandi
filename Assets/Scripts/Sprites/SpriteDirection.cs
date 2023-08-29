using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SpriteDirection : MonoBehaviour
{
    [SerializeField] private bool persistent = false;

    // Start is called before the first frame update
    private void Start()
    {
        transform.localRotation = Quaternion.identity;
        transform.rotation = Quaternion.Euler(30, 45, 0);
    }

    private void Update()
    {
        if(persistent)
        {
            transform.localRotation = Quaternion.identity;
            transform.rotation = Quaternion.Euler(30, 45, 0);
        }
    }
}
