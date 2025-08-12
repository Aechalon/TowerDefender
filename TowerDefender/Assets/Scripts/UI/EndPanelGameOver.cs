public class EndPanelGameOver : EndPanel
{
    public void TryAgain()
    {
        GameClientSDK.Instance.StartGame(LevelManager.Instance.CurrentLevel.LevelIndex);
        
        GameSceneManager.Instance.TransitionToScene(2);
    }
    public void RetryScene()
    {
        GameSceneManager.Instance.TransitionToScene(2);
    }
    public void ExitToMain()
    {
        GameSceneManager.Instance.TransitionToScene(1);
    }
}
