
using System.Collections.Generic;
using UnityEngine;

public class WorldGenerator : MonoBehaviour
{
    [SerializeField] private GenerationSettings _generationSettings;

    [SerializeField] private GameObject _prefab;
    [SerializeField] private Material _material;

    WorldData _worldData = new WorldData();
    PlaneGenerator _planeGenerator = new PlaneGenerator();

    private List<IWorldGenerationStep> _generationSteps;

    private void Start()
    {
        _generationSettings = new GenerationSettings();


        //foreach (IWorldGenerationStep step in _generationSteps)
        //{
        //    step.Generate(worldData, _generationSettings);
        //}


        //planeInstance = Instantiate(_prefab, _generationSettings.Position, Quaternion.identity);

        //planeInstance.GetComponent<MeshRenderer>().sharedMaterial = _material;
        //planeInstance.GetComponent<MeshFilter>().sharedMesh = worldData.Mesh;

        //planeGenerator.Generate(worldData, _generationSettings);

        //Debug.Log("first");

        GeneratePlane();
    }

    private void GeneratePlane()
    {
        _worldData.meshList = new List<GameObject>();
        _worldData.Mesh = new Mesh();
        GameObject planeInstance = new GameObject();

        planeInstance = Instantiate(_prefab, _generationSettings.Position, Quaternion.identity);

        planeInstance.GetComponent<MeshRenderer>().sharedMaterial = _material;
        planeInstance.GetComponent<MeshFilter>().sharedMesh = _worldData.Mesh;

        _planeGenerator.Generate(_worldData, _generationSettings);
    }

}
