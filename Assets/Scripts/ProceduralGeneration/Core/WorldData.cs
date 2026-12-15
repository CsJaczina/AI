using System.Collections.Generic;
using UnityEngine;

public class WorldData
{
    public List<GameObject> objectList { get; set; } = new List<GameObject>();
    public List<Mesh> meshList { get; set; } = new List<Mesh>();
    public Mesh Mesh {  get; set; }
}
