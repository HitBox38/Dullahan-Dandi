using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class WallsGenerator : MonoBehaviour
{
    [SerializeField] private Mesh wallMesh;
    [SerializeField] private Material wallMaterial;

    [SerializeField] private Vector2 roomSize;

    [SerializeField] private Vector2 wallSize;

    private List<Matrix4x4> wallMatricesN;

    // Start is called before the first frame update
    void Start()
    {
        CreateWalls();
    }

    // Update is called once per frame
    void Update()
    {
        RenderWalls();
    }

    private void CreateWalls()
    {
        wallMatricesN = new List<Matrix4x4>();

        int wallCount = Mathf.Max(1, Mathf.RoundToInt(roomSize.x / wallSize.x));
        float scale = roomSize.x / wallCount / wallSize.x; 

        for(int i = 0; i < wallCount; i++)
        {
            Vector3 t = transform.position + new Vector3(-roomSize.x / 2 + wallSize.x / 2 + i * wallSize.x, 0, -roomSize.y / 2);
            Quaternion r = transform.rotation;
            Vector3 s = new(scale, 1, 1);

            Matrix4x4 mat = Matrix4x4.TRS(t, r, s);
            wallMatricesN.Add(mat);
        }
    }

    private void RenderWalls()
    {
        if(wallMatricesN != null)
        {
            Graphics.DrawMeshInstanced(wallMesh, 0, wallMaterial, wallMatricesN.ToArray(), wallMatricesN.Count);
        }
    }

}
