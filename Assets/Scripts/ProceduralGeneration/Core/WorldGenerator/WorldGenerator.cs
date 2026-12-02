using NUnit.Framework;
using UnityEngine;

public class WorldGenerator : MonoBehaviour
{
    [SerializeField] private GenerationSettings _generatonSettings;

    private List _generationSteps;

    private void Start()
    {
        WorldData worldData = new WorldData();

        foreach (IWorldGenerationStep step in _generationSteps)
        {
            step.Generate(worldData, _generatonSettings);
        }
    }
}
