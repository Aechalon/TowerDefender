using System.Collections;
using UnityEngine;

public class WallMountHint : MonoBehaviour
{
    public Material WallMountMaterial;
    Color32 defaultColor;
    private void Awake()
    {
        defaultColor = WallMountMaterial.color;
        if (WallMountMaterial == null) return;
        StartCoroutine(Show());
    }
    private IEnumerator Show()
    {
        defaultColor.a = 0;
        WallMountMaterial.color =
            new Color32(defaultColor.r, defaultColor.g, defaultColor.b, defaultColor.a);
        yield return new WaitForSeconds(2f);
        while(defaultColor.a < 100)
        {
            WallMountMaterial.color =
            new Color32(defaultColor.r, defaultColor.g, defaultColor.b, defaultColor.a += 2);
           yield return new WaitForSeconds(.01f);
        }
        yield return new WaitForSeconds(.1f);
        StartCoroutine(Hide());
    }
    private IEnumerator Hide()
    {
        WallMountMaterial.color =
            new Color32(defaultColor.r, defaultColor.g, defaultColor.b, 100);
        yield return new WaitForSeconds(.5f);
        while (defaultColor.a > 0)
        {
            WallMountMaterial.color =
       new Color32(defaultColor.r, defaultColor.g, defaultColor.b, defaultColor.a -= 2);
            yield return new WaitForSeconds(.01f);
        }
    }

}
