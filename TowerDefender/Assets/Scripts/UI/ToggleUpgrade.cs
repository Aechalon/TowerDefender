using UnityEngine;
using UnityEngine.UI;

public class ToggleUpgrade : MonoBehaviour
{
    private Animation _panelAnimation;
    private bool _toggle = false;
    string[] clips;
    private void Awake()
    {
        _panelAnimation = GetComponentInChildren<Animation>();
        GetComponentInChildren<Toggle>().onValueChanged.AddListener(ToggleInteraction);
        int i = 0;
        clips = new string[2];
        foreach (AnimationState anim in _panelAnimation)
        {
            clips[i] = anim.name;
            i+=1;
        }

    }

    public void ToggleInteraction(bool interact)
    {
        _toggle = !_toggle;
        _panelAnimation.Play(_toggle ? clips[0] : clips[1]);
    }
}
