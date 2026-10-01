using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public int TotalPossibleScore { get; private set; }
    public int PossibleGrade { get; private set; }
    public int CurrentSpeed { get; private set; }
    public bool GamePause { get; private set; }
    public bool GameOver { get; private set; }

    public OnSettingsChanged SettingsChanged;
    public delegate void OnSettingsChanged();

    public void SetGamePause(bool pause)
    {
        GamePause = pause;
        Time.timeScale = pause ? 0 : CurrentSpeed;
    }

    private void Awake()
    {
        #region Singleton
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
            Destroy(gameObject);
        #endregion
        CurrentSpeed = 1;
    }
    private void Start()
    {
        GameClientSDK.Instance.RequestGameRecord();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    #region Scene Management 
    public void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // GameManager persists across scenes, so clear the previous run's game over state
        // otherwise LevelSpawner exits its wave loop immediately and nothing spawns
        GameOver = false;

        // Release all assets from previous scene
        AssetLoader.Instance.ReleaseAllAssets();
        
        // Your existing code
        AudioManager.Instance.RefreshSFXList();
        GameClientSDK.Instance.RequestGameRecord();
    }
    public void LoadScene(int index)
    {
        SceneManager.LoadScene(index);
    }

    #endregion

    #region Game Related Func

    public void SetGameOver()
    {
        if (GameOver) return;
        AudioManager.Instance.Stop("AmbienceBGM");
        GameOver = true;
        Player.Instance.SaveData();
#if UNITY_WEBGL && !UNITY_EDITOR
        GameClientSDK.Instance.EndGame();
#endif
        LevelManager.Instance.LevelOver();
        UIHandler.Instance.GetPanel(UIContent.Content.GameOver).gameObject.SetActive(true);
        Player.Instance.SetPlayerOnMenu(true);
        LevelSpawner.Instance.StopWaveSpawn();
    }

    public void SetLevelClear()
    {
        if (GameOver) return;
        AudioManager.Instance.Stop("AmbienceBGM");
        EndPanelSuccess endPanelSuccess =
        UIHandler.Instance.GetPanel(UIContent.Content.LevelClear).GetComponent<EndPanelSuccess>();
        int starsEarned = CalculateGrade();
        Player.Instance.FinalGrade(starsEarned);
        endPanelSuccess.gameObject.SetActive(true);
        endPanelSuccess.ShowResult(starsEarned);

        Player.Instance.SaveData();
#if UNITY_WEBGL && !UNITY_EDITOR
        GameClientSDK.Instance.EndGame();
#endif
        GameOver = true;
        Player.Instance.PlayerID = string.Empty;
        LevelManager.Instance.LevelOver();

        GameSceneManager.Instance.SetPlayerReady(false);
        LevelSpawner.Instance.StopWaveSpawn();
    }
    public void IncreaseSpeed()
    {
        CurrentSpeed = CurrentSpeed > 3 ? 1 : CurrentSpeed + 1;
        if (GamePause) return;
        Time.timeScale = CurrentSpeed;
    }
    public void ResetSpeed()
    {
        CurrentSpeed = 1;
        Time.timeScale = 1;
    }

    public int CalculateGrade()
    {
        PossibleGrade = DefaultGameSettings.DefaultPossibleGrade;
        int[] totalMobs = LevelManager.Instance.MobCount;
        int playerScore = Player.Instance.Score;
        float baseGrade = DefaultGameSettings.DefaultCastleHealth
            * PossibleGrade * .01f;
        int bonusGrade = 0;
        foreach (GateUnitEntity unit in Player.Instance.PlayerUnit)
            if (unit.GateHealth > 0)
                bonusGrade += 3;
        for (int i = 0; i < totalMobs.Length; i++)
        {
            TotalPossibleScore +=
            (i + 1) * totalMobs[i] * DefaultGameSettings.DefaultMobScoreMultiplier;

        }

        int pointsToDeduct = 0;
        int scoreQuo = 0;
        if (TotalPossibleScore != 0 && playerScore != 0)
            scoreQuo = TotalPossibleScore / playerScore;

        int quoValue = (scoreQuo <= DefaultGameSettings.DefaultPassingValue
            ? 0 : scoreQuo) * DefaultGameSettings.DefaultGradeMultiplier;
        int castleHPQuo = DefaultGameSettings.DefaultCastleHealth
            / Player.Instance.CastleHealth;
        int castleHPVal = (castleHPQuo <= DefaultGameSettings.DefaultPassingValue
            ? 0 : castleHPQuo) * DefaultGameSettings.DefaultGradeMultiplier;

        pointsToDeduct += quoValue;
        pointsToDeduct += castleHPVal;


        baseGrade -= pointsToDeduct;

        int totalCalculatedGrade = Mathf.RoundToInt(baseGrade) + bonusGrade;

        int totalGrade =
            totalCalculatedGrade <= 30 ? 0 :
            totalCalculatedGrade <= 40 ? 1 :
            totalCalculatedGrade <= 50 ? 2 : 3;

        return totalGrade;
    }


    #endregion



}
