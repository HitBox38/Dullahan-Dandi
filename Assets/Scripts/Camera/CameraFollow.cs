using System.Collections;
using UnityEngine;
using DG.Tweening;
using System.Collections.Generic;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float speed;
    [SerializeField] private Vector3 offset;
    [Header("Screen Shake")]
    [SerializeField] private float screenShakeDuration = 1;
    [SerializeField] private float screenShakeVibration = 10;
    [SerializeField] private int screenShakeRandomness = 90;
    private Camera cam;

    /*
    [Header("See Through Objects")]
    [SerializeField] private float blankRadius = 2.5f;
    [SerializeField] private float fadeRadius = 4f;
    [SerializeField] private LayerMask seeThroughLayer;
    [SerializeField] private float seeThroughDetectRadius = 2.5f;


    // private List<GameObject> lastChangedObjects = new();

    const int maxColliders = 4; // Maximum number of colliders to expect
*/
    private void OnEnable()
    {
        if(!target) 
        {
            target = FindObjectOfType<PlayerMovement>().transform;
        }
        cam = Camera.main;
        PlayerHealthManager.OnPlayerHit += ShakeScreen;
    }

    private void OnDisable()
    {
        PlayerHealthManager.OnPlayerHit -= ShakeScreen;
    }

    private void FixedUpdate()
    {
        if(target) 
        {
            transform.position = Vector3.Lerp(transform.position, target.transform.position + offset, speed * Time.fixedDeltaTime);
            // transform.DOMove(target.transform.position + offset, speed * Time.deltaTime); ?? laggy
        }
    }
/*
    private void Update()
    {
        if(!target) return;
        //if (Physics.Raycast(cam.transform.position, (target.transform.position - cam.transform.position).normalized, out RaycastHit hit, 25, seeThroughLayer))
        List<GameObject> currentChangingObjects = new();
        if (SeeThroughRaycasting(out GameObject[] hitObjects, out Vector3 hitPoint))
        {
            // if(lastChangedObject != hitObject[0] && lastChangedMaterial != null)
            // {
            //     lastChangedMaterial.SetFloat("_Radius", 0);
            //     lastChangedMaterial.SetFloat("_BlurRadius", 0);
            // }
            // lastChangedMaterial = hitObject.GetComponent<Renderer>().material;
            // lastChangedObject = hitObject;
            // lastChangedMaterial.SetVector("_Position", hitPoint);
            // lastChangedMaterial.SetFloat("_Radius", blankRadius);
            // lastChangedMaterial.SetFloat("_BlurRadius", fadeRadius);

            foreach(GameObject hit in hitObjects)
            {
                lastChangedObjects.Add(hit);
                currentChangingObjects.Add(hit);
                Material mat = hit.GetComponent<Renderer>().material;
                mat.SetVector("_Position", hitPoint);
                mat.SetFloat("_Radius", blankRadius);
                mat.SetFloat("_BlurRadius", fadeRadius);
            }
            if (currentChangingObjects.Count <= 0)
            {
                List<GameObject> temp = new(lastChangedObjects);
                foreach(GameObject obj in temp)
                {
                    Material mat = obj.GetComponent<Renderer>().material;
                    mat.SetFloat("_Radius", 0);
                    mat.SetFloat("_BlurRadius", 0);
                    lastChangedObjects.Remove(obj);
                }
            }
            else
            {
                List<GameObject> temp = new(lastChangedObjects);
                foreach(GameObject obj in temp)
                {
                    if(currentChangingObjects.Contains(obj)) continue;
                    Material mat = obj.GetComponent<Renderer>().material;
                    mat.SetFloat("_Radius", 0);
                    mat.SetFloat("_BlurRadius", 0);
                    lastChangedObjects.Remove(obj);
                }
            }
            return;
        }
        List<GameObject> tempor = new(lastChangedObjects);
        foreach(GameObject obj in tempor)
        {
            Material mat = obj.GetComponent<Renderer>().material;
            mat.SetFloat("_Radius", 0);
            mat.SetFloat("_BlurRadius", 0);
            lastChangedObjects.Remove(obj);
        }
    }

    private bool SeeThroughRaycasting(out GameObject[] gameObjects, out Vector3 point)
    {

        if (RayCastFromCamera((target.transform.position - cam.transform.position).normalized, out GameObject[] objs, out Vector3 hitPoint))
        {
            gameObjects = objs;
            point = hitPoint;
            return true;
        }
        else if (RayCastFromCamera(((target.transform.position + Vector3.right) - cam.transform.position).normalized, out objs, out hitPoint))
        {
            gameObjects = objs;
            point = hitPoint;
            return true;
        }
        else if(RayCastFromCamera(((target.transform.position + Vector3.left) - cam.transform.position).normalized, out objs, out hitPoint))
        {
            gameObjects = objs;
            point = hitPoint;
            return true;
        }
        else if(RayCastFromCamera(((target.transform.position + Vector3.up) - cam.transform.position).normalized, out objs, out hitPoint))
        {
            gameObjects = objs;
            point = hitPoint;
            return true;
        }
        else if(RayCastFromCamera(((target.transform.position + Vector3.down) - cam.transform.position).normalized, out objs, out hitPoint))
        {
            gameObjects = objs;
            point = hitPoint;
            return true;
        }
        else if(RayCastFromCamera(((target.transform.position + Vector3.right + Vector3.up) - cam.transform.position).normalized, out objs, out hitPoint))
        {
            gameObjects = objs;
            point = hitPoint;
            return true;
        }
        else if(RayCastFromCamera(((target.transform.position + Vector3.left + Vector3.up) - cam.transform.position).normalized, out objs, out hitPoint))
        {
            gameObjects = objs;
            point = hitPoint;
            return true;
        }
        else if(RayCastFromCamera(((target.transform.position + Vector3.right + Vector3.down) - cam.transform.position).normalized, out objs, out hitPoint))
        {
            gameObjects = objs;
            point = hitPoint;
            return true;
        }
        else if(RayCastFromCamera(((target.transform.position + Vector3.left + Vector3.down) - cam.transform.position).normalized, out objs, out hitPoint))
        {
            gameObjects = objs;
            point = hitPoint;
            return true;
        }
        gameObjects = null;
        point = Vector3.zero;
        return false;
    }

    private bool RayCastFromCamera(Vector3 inputTargetPosition, out GameObject[] collidedObjects, out Vector3 point)
    {
        if(Physics.Raycast(cam.transform.position, inputTargetPosition, out RaycastHit hit, 25, seeThroughLayer))
        {
            List<GameObject> collidedList = new()
            {
                hit.collider.gameObject
            };
            Collider[] cols = new Collider[maxColliders];
            int numColliders = Physics.OverlapSphereNonAlloc(hit.point, seeThroughDetectRadius, cols, seeThroughLayer);

            for (int i = 0; i < numColliders; i++)
            {
                collidedList.Add(cols[i].gameObject);
            }
            collidedObjects = collidedList.ToArray();
            point = hit.point;
            return true;
        }
        collidedObjects = null;
        point = Vector3.zero;
        return false;
    }
*/
    private void ShakeScreen()
    {
        cam.DOShakePosition(screenShakeDuration, screenShakeVibration, screenShakeRandomness);
        StartCoroutine(ReturnToOriginalPosDelayed());
    }

    private IEnumerator ReturnToOriginalPosDelayed()
    {
        yield return new WaitForSeconds(screenShakeDuration);
        cam.transform.DOLocalMove(new(0, 0, -10), 0);
    }
}
