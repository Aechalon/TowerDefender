using UnityEngine;
using UnityEngine.SceneManagement;

public class CanvasFadeEvent : MonoBehaviour
{
    public void PlayAnimation() => GetComponent<Animation>().Play();
    public void EndEvent(int index) => SceneManager.LoadScene(index);
}
