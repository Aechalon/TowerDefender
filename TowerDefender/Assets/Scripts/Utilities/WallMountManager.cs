using System.Collections;
using UnityEngine;

public class WallMountManager : MonoBehaviour
{
    public static WallMountManager Instance;
    public const int DefaultMaxArchers = 10;

    [Tooltip("Max archers each child WallMount can hold")]
    [Min(0)] public int MaxArchersPerMount = DefaultMaxArchers;

    public Color32 DefaultColor;
    public byte MaxTransparency = 100;
    public Material WallMountMaterial;
    public bool IsPlaying {  get; private set; }

    private void Awake()
    {
        Instance = this;
        IsPlaying = false;    
    }

    public void ShowHint()
    {
        if (WallMountMaterial == null) return;
        StartCoroutine(Show());
    }
 
    private IEnumerator Show()
    {
        if(IsPlaying) yield break;
        IsPlaying = true;
        DefaultColor.a = 0;
        WallMountMaterial.color =
            new Color32(DefaultColor.r, DefaultColor.g, DefaultColor.b, DefaultColor.a);
        while(DefaultColor.a < MaxTransparency)
        {
            WallMountMaterial.color =
            new Color32(DefaultColor.r, DefaultColor.g, DefaultColor.b, DefaultColor.a += 2);
           yield return new WaitForSeconds(.01f);
        }
        yield return new WaitForSeconds(.1f);
        StartCoroutine(Hide());
    }
    private IEnumerator Hide()
    {
        WallMountMaterial.color =
            new Color32(DefaultColor.r, DefaultColor.g, DefaultColor.b, MaxTransparency);
        yield return new WaitForSeconds(.5f);
        while (DefaultColor.a > 0)
        {
            WallMountMaterial.color =
       new Color32(DefaultColor.r, DefaultColor.g, DefaultColor.b, DefaultColor.a -= 2);
            yield return new WaitForSeconds(.01f);
        }
        IsPlaying = false;
    }

}
