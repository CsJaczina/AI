using System.Runtime.CompilerServices;
using UnityEngine;

public class PlaneGenerator : MonoBehaviour, IWorldGenerationStep
{
    [SerializeField] private MeshRenderer _meshRenderer;
    [SerializeField] private Material _material;
    [SerializeField] private MeshFilter _meshFilter;
    [SerializeField] private int _seed;
    [SerializeField] private int _height;
    [SerializeField] private int _width;


    private WorldData _planeData;
    private GenerationSettings _seedGeneration;

    [SerializeField] private int _resolution;
    [SerializeField] private float _yOffsetRange;


    private void Awake()
    {
        SeedGenerator();
        
        _meshRenderer.sharedMaterial = _material;

        

        _planeData = new WorldData();
        _seedGeneration = new GenerationSettings();


        _planeData.Mesh = new Mesh();
        _meshFilter.sharedMesh = _planeData.Mesh;

        _seedGeneration.Seed = _seed;

        Generate(_planeData, _seedGeneration);

    }

    //public void Generate(WorldData meshData, GenerationSettings seedGeneration)
    //{
    //    int resSquared = _resolution * _resolution;
    //    int resMinusOne = _resolution - 1;
    //    int resMinusOneSquared = resMinusOne * resMinusOne;

    //    Vector3[] verts = new Vector3[resSquared];
    //    int[] indexes = new int[resMinusOneSquared * 2 * 3]; //indexes for the vertexes the triangles use 

    //    int triIndex = 0;

    //    for (int y = 0, i = 0; y < _resolution; y++)
    //    {
    //        for (int x = 0; x < _resolution; x++, i++)
    //        {
    //            verts[i].x = x * _width;
    //            verts[i].z = y * _height;

    //            if (y < resMinusOne && x < resMinusOne) // puts the triangles
    //            {
    //                indexes[triIndex + 0] = i;
    //                indexes[triIndex + 1] = i + _resolution;
    //                indexes[triIndex + 2] = i + _resolution + 1;

    //                indexes[triIndex + 3] = i;
    //                indexes[triIndex + 4] = i + _resolution + 1;
    //                indexes[triIndex + 5] = i + 1;

    //                triIndex += 6;
    //            }
    //        }
    //    }


    //    _planeData.Mesh.Clear();
    //    _planeData.Mesh.SetVertices(verts);
    //    _planeData.Mesh.SetTriangles(indexes, 0);
    //    _planeData.Mesh.RecalculateNormals();
    //}

    
    private void SeedGenerator()
    {
        UnityEngine.Random.InitState(_seed);

        System.Random rng = new System.Random(_seed);
    }

    public void Generate(WorldData meshData, GenerationSettings seedGeneration)
    {
        int resSquared = _resolution * _resolution;
        int resMinusOne = _resolution - 1;
        int resMinusOneSquared = resMinusOne * resMinusOne;

        Vector3[] verts = new Vector3[resSquared];
        int[] indexes = new int[resMinusOneSquared * 2 * 3]; //indexes for the vertexes the triangles use 

        int triIndex = 0;

        for (int y = 0, i = 0; y < _resolution; y++)
        {
            for (int x = 0; x < _resolution; x++, i++)
            {
                verts[i].x = (x / (float)resMinusOne - 0.5f) * _width;
                verts[i].z = (y / (float)resMinusOne - 0.5f) * _height;
                verts[i].y = Random.Range(_yOffsetRange * -1, _yOffsetRange);

                if (y < resMinusOne && x < resMinusOne) // puts the triangles
                {
                    indexes[triIndex + 0] = i;
                    indexes[triIndex + 1] = i + _resolution;
                    indexes[triIndex + 2] = i + _resolution + 1;

                    indexes[triIndex + 3] = i;
                    indexes[triIndex + 4] = i + _resolution + 1;
                    indexes[triIndex + 5] = i + 1;

                    triIndex += 6;
                }
            }
        }


        _planeData.Mesh.Clear();
        _planeData.Mesh.SetVertices(verts);
        _planeData.Mesh.SetTriangles(indexes, 0);
        _planeData.Mesh.RecalculateNormals();
    }

}
