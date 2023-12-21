using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallUnrenderer : MonoBehaviour
{
    [SerializeField] private float blankRadius = 2.5f;
    [SerializeField] private float fadeRadius = 4f;

    private List<GameObject> treesToSeeThrough = new();

    private void Update()
    {
        Vector3 blankPoint = transform.position + new Vector3(-2f, 0 -2f);
        foreach(GameObject treeObj in treesToSeeThrough)
        {
            treeObj.GetComponent<Renderer>().material.SetVector("_Position", blankPoint);
        }
    }

    private void OnTriggerEnter(Collider col)
    {
        treesToSeeThrough.Add(col.gameObject);
        Material mat = col.GetComponent<Renderer>().material;
        // mat.SetVector("_Position", transform.position);
        mat.SetFloat("_Radius", blankRadius);
        mat.SetFloat("_BlurRadius", fadeRadius);
    }

    private void OnTriggerExit(Collider col)
    {
        if(treesToSeeThrough.Contains(col.gameObject)) treesToSeeThrough.Remove(col.gameObject);
        Material mat = col.GetComponent<Renderer>().material;
        mat.SetVector("_Position", Vector3.zero);
        mat.SetFloat("_Radius", 0);
        mat.SetFloat("_BlurRadius", 0);
    }
}
