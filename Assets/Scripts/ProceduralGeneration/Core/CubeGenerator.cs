using UnityEngine;

public class CubeGenerator : IWorldGenerationStep
{
    public void Generate(WorldData meshData, GenerationSettings generationSettings)
    {
        Mesh mesh = new Mesh();

        #region Faces

        Vector3 a = new Vector3(0, 0, 0);
        Vector3 b = new Vector3(0, 1, 0);
        Vector3 c = new Vector3(1, 1, 0);
        Vector3 d = new Vector3(1, 0, 0);
        Vector3 e = new Vector3(0, 0, 1);
        Vector3 f = new Vector3(0, 1, 1);
        Vector3 g = new Vector3(1, 1, 1);
        Vector3 h = new Vector3(1, 0, 1);

        #endregion

        int resolution = generationSettings.Resolution;
        float yOffsetRange = generationSettings.YOffsetRange;


        int resSquared = resolution * resolution;
        int resMinusOne = resolution - 1;
        int resMinusOneSquared = resMinusOne * resMinusOne;

        Vector3[] vertecies = new Vector3[resSquared * resolution];
        int[] indexes = new int[resMinusOneSquared * 2 * 3 * 6]; //indexes for the vertexes the triangles use

        int triIndex = 0;


        for (int y = 0, i = 0; y < resolution; y++)
        {
            for (int x = 0; x < resolution; x++, i++)
            {
                vertecies[i].z = (x / (float)resMinusOne - 0.5f);
                vertecies[i].x = (y / (float)resMinusOne - 0.5f);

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

        mesh.Clear();
        mesh.SetVertices(vertecies);
        mesh.SetTriangles(indexes, 0);
        mesh.RecalculateNormals();

        meshData.meshList.Add(mesh);


    }
}
