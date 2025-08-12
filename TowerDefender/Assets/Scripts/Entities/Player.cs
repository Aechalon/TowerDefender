using UnityEngine;
public class Player : MonoBehaviour
{
    static public Player Instance { get; private set; }
    public string PlayerID;
    public int CastleHealth = 100;
    public int CastleLevel = 1;
    public int Score = 0;
    public int Star = 0;
    public int CurrentWave = 1;
    public int CurrentLevel = 1;
    public int SelectedMount = -1;
    public int[] UnitLevel = new int[7];
    public int[] HeroLevel = new int[3];
    public int[] ArcherMount = new int[5];
    public bool[] DeadHero = new bool[3];
    public BaseGold PlayerGold;
    public BaseMana PlayerMana;
    public GateUnitEntity[] PlayerUnit = new GateUnitEntity[4];
    public GameObject[] GateHero = new GameObject[4];

    public Gate[] Gate = new Gate[4];
    public bool OnMenu {  get; private set; }
    public AudioSource Source { get; private set; }

    public OnGoldUpdate OnPurchase;
    public delegate void OnGoldUpdate();

    public void RemoveGold(int cost)
    {
        Source.Play();
        PlayerGold.Gold -= cost;
        UIHandler.Instance.GetText(UIContent.Content.Gold).RefreshText();
        OnPurchase?.Invoke();
    }
   

    public void SetPlayerOnMenu(bool onMenu) => OnMenu = onMenu;

    private void Awake()
    {
        Instance = this;
        PlayerGold = new BaseGold();
        PlayerMana = new BaseMana();    
        Source = GetComponent<AudioSource>();
        Star = 0;
        DeadHero = new bool[3];
        HeroLevel = new int[3] { 1, 1, 1 }; 
        ArcherMount = new int[5]; 
        Gate = new Gate[4];
        GateHero = new GameObject[4];

        string savedData = string.Empty;
        
        #if UNITY_WEBGL && !UNITY_EDITOR
        GameClientSDK.Instance.UpdatePlayerWithStoredId();
        savedData = GameClientSDK.Instance.CurrentSaveData;
        #endif
        SaveSystem.Load(savedData);
        for (int i = 0; i < PlayerUnit.Length; i++)
        {
            if (PlayerUnit[i] == null)
                PlayerUnit[i] = new GateUnitEntity();
            
        }
    }
    private void Start()
    {
        AudioManager.Instance.AddSFX(Source);
    }
    /*
    public void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            // Clear current data first
            #if UNITY_WEBGL && !UNITY_EDITOR
            GameClientSDK.Instance.SetCurrentSaveData(string.Empty);
            GameClientSDK.Instance.RequestNewGame();
            GameSceneManager.Instance.TransitionToScene(1);
            #endif
        }
        if (Keyboard.current.homeKey.wasPressedThisFrame)
        {
            GameManager.Instance.SetLevelClear();
        }
        if (Keyboard.current.endKey.wasPressedThisFrame)
        {
            GameManager.Instance.SetGameOver();
        }
        if (Keyboard.current.deleteKey.wasPressedThisFrame)
        {
            GameClientSDK.Instance.RequestGameData();
            #if UNITY_WEBGL && !UNITY_EDITOR
            GameClientSDK.Instance.LoadGameData(GameClientSDK.Instance.CurrentSaveData);
            #endif
        }
        if (Keyboard.current.pageUpKey.wasPressedThisFrame)
        {
            Player.Instance.SaveData();
        }
    
    }
    */

    public void StartWave()
    {
        CurrentWave = 1;
        UIHandler.Instance
            .GetText(UIContent.Content.Wave).RefreshText();
        UIHandler.Instance
            .GetButton(UIContent.Content.Wave).ButtonComponent.interactable = false;
        LevelSpawner.Instance.PlayerReady();
    }

    #region Data Processing

    public void FinalGrade(int i)
    {
        Star = i;
    }
    public void LevelClear()
    {
        CurrentLevel += 1;
    }

    public void SaveData()
    {
        SaveManager.Save(this);
    }


    #endregion

}


