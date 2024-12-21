using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    static public Player Instance { get; private set; }

    public int PlayerID;
    public int OwnedGold = 0;
    public int CurrentWave = 0; 
    public int[] UnitLevel = new int[7];
    public GateUnit[] OwnedGateUnit = new GateUnit[4];
    public GameObject[] GateHero = new GameObject[4];

    public bool SettingsChanged;
    public int PanSpeed;
    public int ZoomSpeed;
    public float BGM, SFX;

    [HideInInspector] public Gate[] Gate = new Gate[4];
    [HideInInspector] public UIText WaveText;
    [HideInInspector] public UIText GoldText;
    [HideInInspector] public UIButton WaveButton;
    public bool OnMenu {  get; private set; }
    private AudioSource _source;

    public void OnSettingsChanged() => _source.volume = SFX;
   

    public void SetPlayerOnMenu(bool onMenu) => OnMenu = onMenu;

    private void Update()
    {
        if(Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            SaveData();
        }

        if (Keyboard.current.f1Key.wasPressedThisFrame)
        {
            Debug.Log("Data Deleted");
            PlayerPrefs.DeleteAll();
        }
 
    }
    private void Awake()
    {
        Instance = this;
        _source = GetComponent<AudioSource>();
        Gate = new Gate[4];
        GateHero = new GameObject[4];
        PanSpeed = DefaultGameSettings.DefaultPanSpeed;
        ZoomSpeed = DefaultGameSettings.DefaultZoomSpeed;
        BGM = DefaultGameSettings.DefaultBGMVolume;
        SFX = DefaultGameSettings.DefaultSFXVolume;
        OwnedGold = DefaultGameSettings.DefaultStartingGold;
        if(!LoadData()) SaveData();
    }
    private void Start()
    {
        GameManager.Instance.SettingsChanged += OnSettingsChanged;
    }

    #region UnitHandler
    public int GetUnitLevel(UnitLevelType type) => UnitLevel[(int)type];
    public void ModifyUnitLevel(UnitLevelType type, int level) => UnitLevel[(int)type] = level;
    public void AddCoin(int coin) => OwnedGold += coin;
    public void RemoveCoin(int coin)
    {
        _source.Play();
        OwnedGold -= coin;
    }
    public bool PurchaseUnit(int gateID, int unitType, int amount)
    {
        int cost = GetUnitCost(unitType);
        if (OwnedGold < cost) return false;
        OwnedGold -= cost;
        switch (unitType)
        {
            case 0:
                OwnedGateUnit[gateID].Archers = amount;
                break;
            case 1:
                OwnedGateUnit[gateID].Cannons = amount;
                break;
        }
        return true;
    }

    public int GetUpgradeCost(UnitLevelType type)
    {
        int costMultiplier = 100;
        int selectedUnitLevel = GetUnitLevel(type);
        int level = selectedUnitLevel == 0 ? 1 : selectedUnitLevel;
        return (level * level + 1) / 2 * costMultiplier;
    }
    public int GetGateUpgradeCost(int gateID)
    {
        int costMultiplier = (OwnedGateUnit[gateID].GateMaxHealth -
                        (Gate[gateID].MaxHealth - 100)) / 100;
        return (Gate[gateID].IsLargeGate ? LargeGate.BaseUpgradeCost : SmallGate.BaseUpgradeCost) * costMultiplier;
    }

    public int GetUnitCost(int unitType)
    {
        return unitType switch
        {
            0 => Unit.Archer.BaseCost,
            1 => Unit.Cannon.BaseCost,
            _ => Unit.Archer.BaseCost,
        };
    }

    public bool UpgradeUnit(UnitLevelType type)
    {
        int upgradeCost = GetUpgradeCost(type);
        if (OwnedGold < upgradeCost) return false;
        UnitLevel[(int)type] += 1;
        OwnedGold -= upgradeCost;
        return true;
    }

    public void StartWave()
    {
        CurrentWave = 1;
        WaveText.RefreshText();
        WaveButton.ButtonComponent.interactable = false;
        LevelSpawner.Instance.PlayerReady();
    }
    #endregion

    #region Data Processing
    public bool LoadData()
    {
        Player playerData = SaveManager.LoadData();
        if (PlayerID == -1) return false;
        OwnedGold = playerData.OwnedGold;
        CurrentWave = playerData.CurrentWave;
        OwnedGateUnit = playerData.OwnedGateUnit;
        UnitLevel = playerData.UnitLevel;
        SettingsChanged = playerData.SettingsChanged;
        PanSpeed = playerData.PanSpeed;
        ZoomSpeed = playerData.ZoomSpeed;
        BGM = playerData.BGM;
        SFX = playerData.SFX;
        return true;
    }
    public void SaveData()
    {
        Debug.Log("Data Saved");
        SaveManager.SaveData(this);
    }


    #endregion

}
[Serializable]
public class GateUnit
{
    public int GateID = 0;
    public int GateHealth = LargeGate.BaseHealth;
    public int GateMaxHealth = LargeGate.BaseHealth;
    public int Archers = 0;
    public int Cannons = 0;
    public Hero.GateHero GateHero = Hero.GateHero.Empty;
}
public enum UnitLevelType
{
    ArcherDamage,
    ArcherSpeed,
    CannonDamage,
    CannonSpeed,
    ArcherHeroLevel,
    BomberHeroLevel,
    HealerHeroLevel,
}

