using UnityEngine;

public class Flag : MonoBehaviour
{
    public SkinnedMeshRenderer FlagSkin {  get; private set; }

    private void Awake()
    {
        FlagSkin = GetComponentInChildren<SkinnedMeshRenderer>();
    }
}
