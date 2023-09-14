using UnityEngine;

public class SpriteDirection : MonoBehaviour
{
    [SerializeField] private bool persistent = false;

    [SerializeField] private bool matchParentRotation = false;

    private Transform cameraTransform;

    // Start is called before the first frame update
    private void Start()
    {
        if (!cameraTransform) cameraTransform = Camera.main.transform;
        if (!matchParentRotation)
        {
            transform.localRotation = Quaternion.identity;
            transform.rotation = Quaternion.Euler(30, 45, 0);
        }
        else
        {
            transform.rotation = Quaternion.Euler(90, 0, 0) * Quaternion.FromToRotation(transform.forward, -cameraTransform.forward);
        }
    }

    private void Update()
    {
        if(persistent)
        {
            if (!matchParentRotation)
            {
                transform.localRotation = Quaternion.identity;
                transform.rotation = Quaternion.Euler(30, 45, 0);
            }
        }
    }
}
