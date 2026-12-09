
using System.Collections.Generic;
using UnityEngine;

public class WorldGenerator : MonoBehaviour
{
    [SerializeField] private GenerationSettings _generationSettings;

    [SerializeField] private MeshFilter _meshFilter;
    [SerializeField] private Material _material;
    [SerializeField] private MeshRenderer _meshRenderer;

    private List<IWorldGenerationStep> _generationSteps;

    private void Start()
    {
        WorldData worldData = new WorldData();
        PlaneGenerator planeGenerator = new PlaneGenerator();
        _generationSettings = new GenerationSettings();
        worldData.meshList = new List<Mesh>();
        worldData.Mesh = new Mesh();
        

        //foreach (IWorldGenerationStep step in _generationSteps)
        //{
        //    step.Generate(worldData, _generationSettings);
        //}

        _meshRenderer.sharedMaterial = _material;


        planeGenerator.Generate(worldData, _generationSettings, 0);
        _meshFilter.sharedMesh = worldData.meshList[0];
        //Debug.Log("first");
        //planeGenerator.Generate(worldData, _generationSettings, 10);
        //_meshFilter.sharedMesh = worldData.meshList[1];
        //Debug.Log("second");
        //planeGenerator.Generate(worldData, _generationSettings);
        //Debug.Log("third");
        //planeGenerator.Generate(worldData, _generationSettings);
    }

}
