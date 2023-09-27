using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class WallObjectOrientation : MonoBehaviour
{

    [SerializeField] bool persistance = false;

    // Start is called before the first frame update
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        if(persistance && transform.rotation.y != 0)
        {
            //transform.rotation = Quaternion.Inverse(parentTransform.rotation);
            for(int i = 0; i < transform.childCount; i++)
            {
                transform.GetChild(i).localRotation = Quaternion.Inverse(transform.rotation);
            }
        }
    }
}
