using UnityEngine;

public class PlaneGenerator : MonoBehaviour
{
    [SerializeField] private MeshRenderer _meshRenderer;
    [SerializeField] private Material _material;
    [SerializeField] private MeshFilter _meshFilter;

    private Mesh _plane;

    [SerializeField] private int _resolution;
    [SerializeField] private float _yOffsetRange;


    private void Awake()
    {
        _meshRenderer.sharedMaterial = _material;

        _plane = new Mesh();
        _meshFilter.sharedMesh = _plane;

        GeneratePlane();
    }



    private void GeneratePlane()
    {
        int resSquared = _resolution * _resolution;
        int resMinusOne = _resolution - 1;
        int resMinusOneSquared = resMinusOne * resMinusOne;

        Vector3[] verts = new Vector3[resSquared];
        int[] tris = new int[resMinusOneSquared * 2 * 3];

        int triIndex = 0;

        for (int x = 0, i = 0; x < _resolution; x++)
        {
            for (int y = 0; y < _resolution; y++, i++)
            {
                verts[i].x = x / (float)resMinusOne - 0.5f;
                verts[i].z = y / (float)resMinusOne - 0.5f;
                verts[i].y = Random.Range(_yOffsetRange * -1, _yOffsetRange);

                if (x < resMinusOne && y < resMinusOne)
                {
                    tris[triIndex + 0] = i;
                    tris[triIndex + 1] = i + _resolution;
                    tris[triIndex + 2] = i + _resolution + 1;

                    tris[triIndex + 3] = i;
                    tris[triIndex + 4] = i + _resolution + 1;
                    tris[triIndex + 5] = i + 1;
                    
                    triIndex += 6;
                }
            }
        }


        _plane.Clear();
        _plane.SetVertices(verts);
        _plane.SetTriangles(tris, 0);
        _plane.RecalculateNormals();


    }

}
