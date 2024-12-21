using UnityEngine;


public class GameOverPanel : MonoBehaviour
{
    public void TryAgain()
    {
        GameSceneManager.Instance.TransitionToScene(1);
    }
    public void ExitToMain()
    {
        GameSceneManager.Instance.TransitionToScene(0);
    }
}
