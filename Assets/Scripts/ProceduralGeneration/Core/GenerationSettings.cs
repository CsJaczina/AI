using System;
using UnityEngine;
[Serializable]
public class GenerationSettings
{

    public float Test;
    public int Seed { get; set; }
    public int minHeight { get; private set; } = 10;
    public int maxHeight { get; private set; } = 50;
    public int minWidth { get; private set; } = 10;
    public int maxWidth { get; private set; } = 50;
    public int minResolution { get; private set; } = 15;
    public int maxResolution { get; private set; } = 100;
    public float _yOffsetRange { get; private set; } = 0.1f;

}
