
using System.Collections.Generic;
using UnityEngine;

public class WorldGenerator : MonoBehaviour
{
    [SerializeField] private GenerationSettings _generationSettings;
    [SerializeField] private List<GenerationSettings> _generationSettingsList;
    [SerializeField] private GameObject _prefab;

    WorldData _worldData = new WorldData();
    PlaneGenerator _planeGenerator = new PlaneGenerator();
    CubeGenerator _cubeGenerator = new CubeGenerator();

    private List<IWorldGenerationStep> _generationSteps;

    private void Start()
    {
        _worldData.Mesh = new Mesh();


        //foreach (IWorldGenerationStep step in _generationSteps)
        //{
        //    step.Generate(worldData, _generationSettings);
        //}

        //GeneratePlane();

        GenerateCube();
    }

    private void GeneratePlane()
    {
        if (_generationSettingsList != null)
        {

            for (int i = 0; i < _generationSettingsList.Count; i++)
            {
                if (_generationSettingsList[i] != null)
                {

                    GameObject planeInstance;

                    planeInstance = Instantiate(_prefab, _generationSettingsList[i].Position, Quaternion.identity);

                    planeInstance.GetComponent<MeshRenderer>().sharedMaterial = _generationSettingsList[i].Material;

                    _planeGenerator.Generate(_worldData, _generationSettingsList[i]);

                    planeInstance.GetComponent<MeshFilter>().sharedMesh = _worldData.meshList[i];

                    _worldData.objectList.Add(planeInstance);
                }
            }
        }
    }
    private void GenerateCube()
    {


        for (int i = 0; i < _generationSettings.numberOfCubes; i++)
        {
            GameObject cubeInstance;

            cubeInstance = Instantiate(_prefab, _generationSettingsList[i].Position, Quaternion.identity);

            cubeInstance.GetComponent<MeshRenderer>().sharedMaterial = _generationSettings.Material;

            _cubeGenerator.Generate(_worldData, _generationSettings);

            cubeInstance.GetComponent<MeshFilter>().sharedMesh = _worldData.meshList[i];

            _worldData.objectList.Add(cubeInstance);
        }

    }

}
