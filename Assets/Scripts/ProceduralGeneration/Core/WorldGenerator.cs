
using System.Collections.Generic;
using UnityEngine;

public class WorldGenerator : MonoBehaviour
{
    [SerializeField] private GenerationSettings _generationSettings;

    [SerializeField] private GameObject _prefab;

    private List<IWorldGenerationStep> _generationSteps;

    private void Start()
    {
        WorldData worldData = new WorldData();
        PlaneGenerator planeGenerator = new PlaneGenerator();
        _generationSettings = new GenerationSettings();
        worldData.meshList = new List<GameObject>();
        GameObject planeInstance = new GameObject();
        worldData.Mesh = new Mesh();


        //foreach (IWorldGenerationStep step in _generationSteps)
        //{
        //    step.Generate(worldData, _generationSettings);
        //}


        planeInstance = Instantiate(_prefab, _generationSettings.Position, Quaternion.identity);

        planeInstance.GetComponent<MeshRenderer>().sharedMaterial = _generationSettings.Material;
        planeInstance.GetComponent<MeshFilter>().sharedMesh = worldData.Mesh;

        planeGenerator.Generate(worldData, _generationSettings);

        Debug.Log("first");
        //planeGenerator.Generate(worldData, _generationSettings, 10);
        //_meshFilter.sharedMesh = worldData.meshList[1];
        //Debug.Log("second");
        //planeGenerator.Generate(worldData, _generationSettings);
        //Debug.Log("third");
        //planeGenerator.Generate(worldData, _generationSettings);
    }

}
