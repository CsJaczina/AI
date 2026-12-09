using System;
using UnityEngine;
[Serializable]
public class GenerationSettings
{
    public int Seed { get; set; }
    public int Height = 10;
    public int Width = 10;
    public int Resolution = 100;
    public float YOffsetRange = 0.1f;
    public Vector3 Position = new Vector3(0,0,0);

    public Material Material;

}
