using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallUnrenderer : MonoBehaviour
{
    [SerializeField] private float blankRadius = 2.5f;
    [SerializeField] private float blankDistance = 20f;
    // [SerializeField] private float fadeRadius = 4f;

    [SerializeField] private Transform playerParent;
    [SerializeField] private LayerMask seeThroughLayer;
    [SerializeField] private float detectionRadius = 5f;  // How far around the player you want to detect
    [Header("Inner Cone Detection UnRender")]
    [SerializeField] private int innerRayCount = 24;  // Number of rays in a full circle (adjust as needed for detection density)
    [SerializeField] private float innerConeAngle = 30f;  // Angle of the cone (degrees)
    [Header("Outer Cone Detection Render")]
    [SerializeField] private int outerRayCount = 36;  // Number of rays in a full circle (adjust as needed for detection density)
    [SerializeField] private float outerConeAngle = 45f;  // Angle of the cone (degrees)

    private readonly List<Collider> treesToSeeThrough = new();

    private void Update()
    {
        // Vector3 origin = Camera.main.transform.position;
        // Vector3 targetDirection = (playerParent.position - origin).normalized;

        // // Calculate the rotation needed for the first ray on the edge of the cone
        // Quaternion startRotation = Quaternion.AngleAxis(-coneAngle / 2, Vector3.up);

        // for (int i = 0; i < rayCount; i++) {
        //     // Rotate around the up axis by the step size for each ray
        //     Quaternion rotation = Quaternion.AngleAxis((coneAngle / (rayCount - 1)) * i, Vector3.up);
        //     Quaternion directionRotation = startRotation * rotation;
        //     Vector3 rayDirection = directionRotation * targetDirection;

        //     // Cast the ray
        //     CastRayToWallUnrender(origin, rayDirection, targetDirection);
            
        //     Debug.DrawRay(origin, rayDirection * detectionRadius, Color.red, 0.1f);
        // }

        CastConeRayCast(innerConeAngle, innerRayCount, true);
        CastConeRayCast(outerConeAngle, outerRayCount, false);
    }

    private void CastConeRayCast(float coneAngle, int rayCount, bool unRender)
    {
        Vector3 origin = Camera.main.transform.position;
        Vector3 direction = (playerParent.position - origin).normalized; // This is the central axis of the cone

        float coneLength = detectionRadius; // This should be the length from the tip of the cone to the base
        float coneRadius = coneLength * Mathf.Tan(coneAngle * Mathf.Deg2Rad / 2); // Radius of the cone base

        for (int i = 0; i < rayCount; i++) {
            // Calculate the angle for this ray
            float angle = 360.0f * i / rayCount;

            // Calculate the direction of the ray on the base of the cone
            Vector3 baseDirection = Quaternion.Euler(0, angle, 0) * Vector3.forward; // Rotate around Y axis

            // Calculate the actual 3D position on the base of the cone
            Vector3 basePosition = origin + direction * coneLength + baseDirection * coneRadius;

            // Calculate the direction from the tip of the cone to the position on the base
            Vector3 rayDirection = (basePosition - origin).normalized;

            if(unRender)
            {
                CastRayToWallUnrender(origin, rayDirection, rayDirection);
                Debug.DrawRay(origin, rayDirection * detectionRadius, Color.red, 0.1f);
            }
            else 
            {
                CastRayToWallRender(origin, rayDirection, rayDirection);
                Debug.DrawRay(origin, rayDirection * detectionRadius, Color.green, 0.1f);
            }
        }
    }

    private void CastRayToWallUnrender(Vector3 origin, Vector3 rayDirection, Vector3 targetDirection)
    {
        // Cast the ray
        if (Physics.Raycast(origin, rayDirection, out RaycastHit hit, detectionRadius, seeThroughLayer)) {
            if(hit.transform.CompareTag("Wall"))
            {
                Material mat = hit.collider.GetComponent<Renderer>().material;
                mat.SetVector("_Position", origin + targetDirection * blankDistance);
                if(!treesToSeeThrough.Contains(hit.collider)) 
                {
                    treesToSeeThrough.Add(hit.collider);
                    mat.SetFloat("_Radius", blankRadius);
                }
            }
        }
    }

    private void CastRayToWallRender(Vector3 origin, Vector3 rayDirection, Vector3 targetDirection)
    {
        // Cast the ray
        if (Physics.Raycast(origin, rayDirection, out RaycastHit hit, detectionRadius, seeThroughLayer)) {
            if(hit.transform.CompareTag("Wall"))
            {
                Material mat = hit.collider.GetComponent<Renderer>().material;
                mat.SetVector("_Position", origin + targetDirection * blankDistance);
                if(treesToSeeThrough.Contains(hit.collider)) 
                {
                    treesToSeeThrough.Remove(hit.collider);
                    mat.SetFloat("_Radius", 0);
                }
            }
        }
    }

/*
    private void OnTriggerExit(Collider col)
    {
        if(treesToSeeThrough.Contains(col)) treesToSeeThrough.Remove(col);
        Material mat = col.GetComponent<Renderer>().material;
        mat.SetVector("_Position", Vector3.zero);
        mat.SetFloat("_Radius", 0);
        //mat.SetFloat("_BlurRadius", 0);
    }
    private void OnTriggerEnter(Collider col)
    {
        treesToSeeThrough.Add(col.gameObject);
        Material mat = col.GetComponent<Renderer>().material;
        // mat.SetVector("_Position", transform.position);
        mat.SetFloat("_Radius", blankRadius);
        //mat.SetFloat("_BlurRadius", fadeRadius);
    }

    private void OnTriggerExit(Collider col)
    {
        if(treesToSeeThrough.Contains(col.gameObject)) treesToSeeThrough.Remove(col.gameObject);
        Material mat = col.GetComponent<Renderer>().material;
        mat.SetVector("_Position", Vector3.zero);
        mat.SetFloat("_Radius", 0);
        //mat.SetFloat("_BlurRadius", 0);
    }
*/
}
