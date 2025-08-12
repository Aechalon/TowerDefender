using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSceneManager : MonoBehaviour
{
    [Header("Objects")]
    public Transform WallTransform;
    public GameObject CursorIndicator;
    public ModelViewController CastleMV;
    public bool PlayerReady { get; private set; }

    [Header("UI")]
    public ManaUI ManaUI;
    public ToggleAnimation[] AnimationToggle;
    public GameSettingsUI GameSettings { get; private set; }
    public WallMountHandler WallMountHandler { get; private set; }
    public CastleHandler CastleHandler { get; private set; }
    public TextMeshProUGUI TextCountdown { get; private set; }
    public TextMeshProUGUI TextSpeedMultiplier { get; private set; }

    public static GameSceneManager Instance { get; private set; }


    public void OnClick() => SceneManager.LoadScene(1);

    public void FadeOut(bool state) => UIHandler.Instance
        .GetPanel(UIContent.Content.TransitionFadeOut)
        .gameObject.SetActive(state);
    public void FadeIn(bool state) => UIHandler.Instance
        .GetPanel(UIContent.Content.TransitionFadeIn)
        .gameObject.SetActive(state);
    public UnitHandler UnitHandler { get; private set; }
    public WallMount[] WallMounts { get; private set; }

    public void Awake()
    {
        Instance = this;
        PlayerReady = false;
    }
    public void Start()
    {
        TextSpeedMultiplier = UIHandler.Instance
        .GetButton(UIContent.Content.Speed)
        .transform.GetComponentInChildren<TextMeshProUGUI>();
        WallMounts = WallMountManager.Instance.transform.GetComponentsInChildren<WallMount>();
        WallMountHandler = UIHandler.Instance.GetPanel(UIContent.Content.WallMount).GetComponent<WallMountHandler>();
        CastleHandler = UIHandler.Instance.GetPanel(UIContent.Content.Castle).GetComponent<CastleHandler>();
        GameSettings = UIHandler.Instance.GetPanel(UIContent.Content.Pause).GetComponent<GameSettingsUI>();
        GameSettings.RetrieveSettings();
        TextCountdown = UIHandler.Instance.GetText(UIContent.Content.Countdown).TextComponent;
        AudioManager.Instance.OnIdle(true);
    }
    public void TogglePause(bool pause) => GameManager.Instance.SetGamePause(pause);

    public void OpenGameSettings()
    {
        UIHandler.Instance.GetPanel(UIContent.Content.Pause).gameObject.SetActive(true);
        TogglePause(true);
        GameManager.Instance.SettingsChanged();
    }

    public void SetPlayerReady(bool state)
    {
        if (PlayerReady == state) return;
        PlayerReady = state;
        foreach (ToggleAnimation animationComponent in AnimationToggle)
            animationComponent.ToggleState(state);
    }
    public void CancelHandler()
    {
        if (UnitHandler == null) return;
        UnitHandler.Cancel();
    }
    public void OpenHandler(Gate gate, bool state)
    {
        if (Player.Instance.OnMenu) return;
        UIHandler.Instance.GetPanel(UIContent.Content.Unit).gameObject.SetActive(state);
        if (!state) return;
        if (UnitHandler == null)
            Player.Instance.SetPlayerOnMenu(true);
        UnitHandler = UIHandler.Instance.GetPanel(UIContent.Content.Unit).GetComponent<UnitHandler>();
        UnitHandler.StartCanvas(gate);
    }
    public void SetWallMountPanel(bool state)
    {
        WallMountHandler.gameObject.SetActive(state);
    }
    public void OpenWallMount(WallMount wallMount)
    {
        if (Player.Instance.OnMenu) return;
        /* Instant placement
        if (state)
        {
            StartCoroutine(SpawnUnitInstantly(wallMount));
            return;
        }
    */
        Player.Instance.SetPlayerOnMenu(true);
        WallMountHandler.gameObject.SetActive(true);
        WallMountHandler.StartCanvas(wallMount);

    }
    public void OpenCastleHandler(bool state)
    {
        CastleHandler.gameObject.SetActive(state);
        if (Player.Instance.OnMenu) return;
        if(!state) return;
        CastleHandler.StartCanvas(null);
        Player.Instance.SetPlayerOnMenu(true);
    }
    public void ToggleGameSpeed()
    {
        GameManager.Instance.IncreaseSpeed();
        if (TextSpeedMultiplier == null) return;
        TextSpeedMultiplier.text = GameManager.Instance.CurrentSpeed.ToString() + "x";
    }
    public void ResetGameSpeed()
    {
        GameManager.Instance.ResetSpeed();
        if (TextSpeedMultiplier == null) return;
        TextSpeedMultiplier.text = GameManager.Instance.CurrentSpeed.ToString() + "x";
    }
    public void ClickWallMount()
    {
        if (PlayerReady) return;
        int randomWall = Random.Range(0, WallMounts.Length - 1);
        WallMountHandler.gameObject.SetActive(true);
        WallMountHandler.StartCanvas(WallMounts[randomWall]);
    }

    public void TransitionToScene(int sceneNumber)
    {
        Time.timeScale = 1;
        Player.Instance.SetPlayerOnMenu(false);
        StartCoroutine(IETransition(sceneNumber));
    }
    public int GetCurrentActiveScene() => SceneManager.GetActiveScene().buildIndex;

    private IEnumerator IETransition(int sceneNumber)
    {
        FadeIn(true);
        yield return new WaitForSeconds(1);
        GameManager.Instance.LoadScene(sceneNumber);
    }



}
