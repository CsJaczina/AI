using UnityEngine;

public interface IWorldGenerationStep
{
    void Generate(WorldData worldData, GenerationSettings settings, int pos);
}
