using System.Runtime.CompilerServices;
using UnityEngine;

public class PlaneGenerator : IWorldGenerationStep
{

    public void Generate(WorldData meshData, GenerationSettings generationSettings)
    {
        Mesh mesh = new Mesh();

        int resolution = generationSettings.Resolution;
        int width = generationSettings.Width;
        int height = generationSettings.Height;
        float yOffsetRange = generationSettings.YOffsetRange;


        int resSquared = resolution * resolution;
        int resMinusOne = resolution - 1;
        int resMinusOneSquared = resMinusOne * resMinusOne;

        Vector3[] verts = new Vector3[resSquared];
        int[] indexes = new int[resMinusOneSquared * 2 * 3]; //indexes for the vertexes the triangles use
                                                             //
        Vector2[] uvs = new Vector2[verts.Length];

        int triIndex = 0;

        for (int y = 0, i = 0; y < resolution; y++)
        {
            for (int x = 0; x < resolution; x++, i++)
            {
                verts[i].x = (x / (float)resMinusOne - 0.5f) * width;
                verts[i].z = (y / (float)resMinusOne - 0.5f) * height;
                verts[i].y = Random.Range(yOffsetRange * -1, yOffsetRange);

                uvs[y] = new Vector2(0, 0);
                uvs[y + 1] = new Vector2(0, 1);
                uvs[y + 2] = new Vector2(1, 1);
                uvs[y + 3] = new Vector2(1, 0);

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
        //meshData.Mesh.uv = uvs;

        mesh.Clear();
        mesh.SetVertices(verts);
        mesh.SetTriangles(indexes, 0);
        mesh.RecalculateNormals();
        mesh.uv = uvs;

        meshData.meshList.Add(mesh);


    }

}
