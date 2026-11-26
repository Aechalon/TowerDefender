using System.Collections.Generic;
using UnityEngine;

// Baked mob routes saved as an asset, so the scene doesn't need the A* object at runtime.
// Filled by MobPathManager's "Generate Paths"; read by MobPathManager.GetRandomPath.
[CreateAssetMenu(fileName = "MobPaths", menuName = "Tower Defender/Mob Path Data")]
public class MobPathData : ScriptableObject
{
    public List<MobPathManager.MobPath> Paths = new List<MobPathManager.MobPath>();
    public MobPathManager.MobPath FarthestPath = new MobPathManager.MobPath();
}
