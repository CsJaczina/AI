
using System.Collections.Generic;
using UnityEngine;

public class WorldGenerator : MonoBehaviour
{
    [SerializeField] private GenerationSettings _generationSettings;

    private List<IWorldGenerationStep> _generationSteps;

    private void Start()
    {
        WorldData worldData = new WorldData();
        PlaneGenerator planeGenerator = new PlaneGenerator();

        foreach (IWorldGenerationStep step in _generationSteps)
        {
            step.Generate(worldData, _generationSettings);
        }


        planeGenerator.Generate(worldData, _generationSettings);
        planeGenerator.Generate(worldData, _generationSettings);
        planeGenerator.Generate(worldData, _generationSettings);
        planeGenerator.Generate(worldData, _generationSettings);
    }
}
