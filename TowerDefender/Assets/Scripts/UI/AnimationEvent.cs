using UnityEngine;
using UnityEngine.Events;

public class AnimationEvent : MonoBehaviour
{
    public bool UseTransitionSpeed = false;
    public UnityEvent OnAnimationEnd;
    public UnityEvent OnAnimationStart;
    public Animation AnimationComponent { get; private set; }
    public string[] ClipName { get; private set; }
    public void Awake()
    {
        AnimationComponent = GetComponent<Animation>();
        if (!UseTransitionSpeed) return;
        ClipName = new string[AnimationComponent.GetClipCount()];
        int i = 0;
        foreach (AnimationState state in AnimationComponent)
        {
            ClipName[i] = state.name;
            i++;
        }
        UseSpeed();
    }
    public void UseSpeed()
    {
        if (ClipName == null) return;
        if (ClipName.Length <= 0) return;
        for(int i = 0; i < ClipName.Length; i++)
            AnimationComponent[ClipName[i]].speed = 
                GameSettings.SceneTransitionSpeed;
    }
    public void TriggerStartEvent()
    {
        if (OnAnimationStart.GetPersistentEventCount() <= 0) return;
        OnAnimationStart.Invoke();
    }
    public void TriggerEndEvent()
    {
        if (OnAnimationEnd.GetPersistentEventCount() <= 0) return;
        OnAnimationEnd.Invoke();
    }
    public void DisableGameObject() => gameObject.SetActive(false);

    public void TransitionToScene(int i)
        => GameManager.Instance.LoadScene(i);

}
