
using System.Collections.Generic;
using UnityEngine;

public class WorldGenerator : MonoBehaviour
{
    //[SerializeField] private GenerationSettings _generationSettings;
    [SerializeField] private List<GenerationSettings> _generationSettingsList;
    [SerializeField] private GameObject _prefab;
    [SerializeField] private Material _material;

    WorldData _worldData = new WorldData();
    PlaneGenerator _planeGenerator = new PlaneGenerator();

    private List<IWorldGenerationStep> _generationSteps;

    private void Start()
    {
        //_worldData.objectList = new List<GameObject>();
        //_worldData.meshList = new List<Mesh>();
        _worldData.Mesh = new Mesh();


        //foreach (IWorldGenerationStep step in _generationSteps)
        //{
        //    step.Generate(worldData, _generationSettings);
        //}

        GeneratePlane();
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

                    planeInstance.GetComponent<MeshRenderer>().sharedMaterial = _material;

                    _planeGenerator.Generate(_worldData, _generationSettingsList[i]);

                    planeInstance.GetComponent<MeshFilter>().sharedMesh = _worldData.meshList[i];

                    _worldData.objectList.Add(planeInstance);
                }
            }
        }
    }

}
