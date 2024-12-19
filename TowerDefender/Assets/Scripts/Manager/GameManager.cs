using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public GameObject UnitPanel;
    public bool PlayerReady;
    private int _currentLevel = 0;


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

    

}
