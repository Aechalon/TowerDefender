using UnityEngine;

public class MenuCanvas : MonoBehaviour
{
    public AnimationEvent Event;

    public void StartGame()
    {
        Event.AnimationComponent.Play();
    }
}
