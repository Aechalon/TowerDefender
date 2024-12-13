using UnityEngine;

public class Castle : MonoBehaviour
{
    public static Castle Instance;

    private void Awake()
    {
        Instance = this;
    }

}
