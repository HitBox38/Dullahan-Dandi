using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class WallsGenerator : MonoBehaviour
{
    [SerializeField] private Mesh wallMesh;
    [SerializeField] private Material wallMaterial;

    [SerializeField] private Vector2 wallSize;

    private int wallLength;

    private List<Matrix4x4> wallMatricesN;

    private bool didInitialize = false;

    // Update is called once per frame
    void Update()
    {
        if(didInitialize) RenderWalls();
    }

    public void InitializeWalls(int _wallLength, Vector3 wallPosition, Quaternion wallRotation)
    {
        transform.SetPositionAndRotation(wallPosition, wallRotation);
        wallLength = _wallLength;
        CreateWalls();
    }

    private void CreateWalls()
    {
        wallMatricesN = new List<Matrix4x4>();

        int wallCount = Mathf.Max(1, Mathf.RoundToInt(wallLength / wallSize.x));
        float scale = wallLength / wallCount / wallSize.x; 

        for(int i = 0; i < wallCount; i++)
        {
            Vector3 t = transform.position + new Vector3(-wallLength / 2 + wallSize.x / 2 + i * wallSize.x, 0, 0);
            Quaternion r = transform.rotation;
            Vector3 s = new(scale, 1, 1);

            Matrix4x4 mat = Matrix4x4.TRS(t, r, s);
            wallMatricesN.Add(mat);
        }
        didInitialize = true;
    }

    private void RenderWalls()
    {
        if(wallMatricesN != null)
        {
            Graphics.DrawMeshInstanced(wallMesh, 0, wallMaterial, wallMatricesN.ToArray(), wallMatricesN.Count);
        }
    }

}
