using UnityEngine;

public class ToggleAnimation : MonoBehaviour
{
    public Animation AnimationComponent { get; private set; }
    public string[] ClipName { get; private set; }

    private void Awake()
    {
        AnimationComponent = GetComponent<Animation>();
        ClipName = new string[AnimationComponent.GetClipCount()];
        int i = 0;
        foreach (AnimationState state in AnimationComponent)
        {
            ClipName[i] = state.name;
            i++;
        }

    }
    public void ToggleState(bool state)
    {
        if (ClipName == null) return;
        if(ClipName.Length <= 0) return;
        AnimationComponent.Play(state? ClipName[0] : ClipName[1]);
    }
}
