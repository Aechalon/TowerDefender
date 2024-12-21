using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public bool GameOver {  get; private set; }
  
    public OnSettingsChanged SettingsChanged;
    public delegate void OnSettingsChanged();

    public void SetGameOver(bool state)
    {
        GameOver = state;
        GameSceneManager.Instance.FadeOut(true);
        GameSceneManager.Instance.GameOverPanel.SetActive(true);
        Player.Instance.SetPlayerOnMenu(state);
        TogglePlay(!state);
    }

    public void TogglePlay(bool play)
    {
        Time.timeScale = play ? 1 : 0;
    }
    
    private void Awake()
    {
        #region Singleton
        if (Instance != null && Instance == this)
        {
            Destroy(this.gameObject);
            return;
        }
        else { Instance = this; }
        #endregion
    }
    private void Start()
    {
        SettingsChanged();
    }


}
