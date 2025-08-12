using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class EndPanelSuccess : EndPanel
{
    [SerializeField] private Transform[] _star;
    public Button NextStageButton;

    public void Start()
    {
        if (NextStageButton == null) return;
        NextStageButton.interactable =
            LevelManager.Instance.CurrentLevel.LevelIndex < LevelManager.Instance.GetLevelList().Length - 1;
    }
    public void ExitToMain()
    {
        GameSceneManager.Instance.TransitionToScene(1);
    }
    public void NextLevel()
    {
        GameClientSDK.Instance.StartGame(LevelManager.Instance.CurrentLevel.LevelIndex + 1);
        GameSceneManager.Instance.TransitionToScene(2);
    }
    public void NextScene()
    {
        GameSceneManager.Instance.TransitionToScene(2);
    }
    public void ShowResult(int grade)
    {
        StartCoroutine(IEResults(grade));
    }

    private IEnumerator IEResults(int grade)
    {
        yield return new WaitForSeconds(1);
        for(int i = 0; i < grade; i++)
        {
            yield return new WaitForSeconds(.5f);
            _star[i].gameObject.SetActive(true);
        }
   
    }
}
