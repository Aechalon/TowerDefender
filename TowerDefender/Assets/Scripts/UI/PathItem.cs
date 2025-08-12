using UnityEngine;

public class PathItem : MonoBehaviour
{
    public Transform[] Path { get; private set; }

    public void Awake()
    {
        Path = new Transform[transform.childCount];
        for (int i = 0; i < transform.childCount; i++)     
            Path[i] = transform.GetChild(i); 
    }
    public void CheckReward(Level level)
    {
        Level.Path path = level.HasGold ? Level.Path.Up : level.HasMats ? Level.Path.Down : Level.Path.None; 
        if(path == Level.Path.None) return;
        Path[(int)path].gameObject.SetActive(true);
    }
    public void SetPath(Level.Path direction, bool state) => Path[(int)direction].gameObject.SetActive(state);
 
}
