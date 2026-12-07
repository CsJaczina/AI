using System.Runtime.CompilerServices;
using UnityEngine;

public class PlaneGenerator : IWorldGenerationStep
{
    
    public void Generate(WorldData meshData, GenerationSettings generationSettings, int pos)
    {
        Mesh mesh = new Mesh();

        int resolution = Random.Range(generationSettings.minResolution, generationSettings.maxResolution);
        int width = Random.Range(generationSettings.minWidth, generationSettings.maxWidth);
        int height = Random.Range(generationSettings.minHeight, generationSettings.maxHeight);
        float yOffsetRange = generationSettings._yOffsetRange;

        
        int resSquared = resolution * resolution;
        int resMinusOne = resolution - 1;
        int resMinusOneSquared = resMinusOne * resMinusOne;

        Vector3[] verts = new Vector3[resSquared];
        int[] indexes = new int[resMinusOneSquared * 2 * 3]; //indexes for the vertexes the triangles use 

        int triIndex = 0;

        for (int y = 0, i = 0; y < resolution; y++)
        {
            for (int x = 0; x < resolution; x++, i++)
            {
                verts[i].x = (x / (float)resMinusOne - 0.5f) * width;
                verts[i].z = (y / (float)resMinusOne - 0.5f) * height;
                verts[i].y = Random.Range(yOffsetRange * -1, yOffsetRange) + pos;

                if (y < resMinusOne && x < resMinusOne) // puts the triangles
                {
                    indexes[triIndex + 0] = i;
                    indexes[triIndex + 1] = i + resolution;
                    indexes[triIndex + 2] = i + resolution + 1;

                    indexes[triIndex + 3] = i;
                    indexes[triIndex + 4] = i + resolution + 1;
                    indexes[triIndex + 5] = i + 1;

                    triIndex += 6;
                }
            }
        }



        //meshData.Mesh.Clear();
        //meshData.Mesh.SetVertices(verts);
        //meshData.Mesh.SetTriangles(indexes, 0);
        //meshData.Mesh.RecalculateNormals();

        mesh.Clear();
        mesh.SetVertices(verts);
        mesh.SetTriangles(indexes, 0);
        mesh.RecalculateNormals();

        meshData.meshList.Add(mesh);
    }

}
