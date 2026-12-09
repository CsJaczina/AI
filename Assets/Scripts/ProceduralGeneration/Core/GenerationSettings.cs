using System;
using UnityEngine;
[Serializable]
public class GenerationSettings
{
    public int Seed { get; set; }
    public int Height;
    public int Width;
    public int Resolution;
    public float YOffsetRange;
    public Vector3 Position;

    public Material Material;

}
