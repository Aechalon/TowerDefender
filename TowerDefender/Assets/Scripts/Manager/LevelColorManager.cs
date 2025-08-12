using System;
using UnityEngine;

public class LevelColorManager : MonoBehaviour
{
    public static LevelColorManager Instance;
    public Color CurrentFlagLevelColor {  get; private set; }   
    public string CurrentUnitLevelColor {  get; private set; }
    public int[] LastUnitLevel {  get; private set; }

    public string GetUnitLevelColor(int unitType, int level)
    {
        if (level <= 1)
            return CurrentUnitLevelColor = GetFrameTargetColor(-1);

        for (int i = 0; i < GameSettings.UnitTargetLevel.Length; i++)
            if (level == GameSettings.UnitTargetLevel[i])
            {
                CurrentUnitLevelColor = GetFrameTargetColor(level);
                LastUnitLevel[unitType] = level;   
            }

        return GetFrameTargetColor(LastUnitLevel[unitType]);
     }

    public Color32 GetFlagLevelColor(int level)
    {
        if (level <= 1)
            return CurrentFlagLevelColor = GetTargetColor(-1);
        for (int i = 0; i < GameSettings.FlagTargetLevel.Length; i++)
            if (level > GameSettings.FlagTargetLevel[i])
                CurrentFlagLevelColor = GetTargetColor(GameSettings.FlagTargetLevel[i]);
        return CurrentFlagLevelColor;
    }

    public String GetFrameTargetColor(int level)
    {
        string framePath = GameResourcePath.UnitUpgradeFramePath;
        string fileType = ".png";
        return framePath + (level switch
        {
            2 => 1,
            4 => 2,
            6 => 3,
            8 => 4,
            10 => 5,
            12 => 6,
            _ => 1,
        }) + fileType;
    }
    public Color32 GetTargetColor(int level)
    {
        return level switch
        {
            0 => new Color32(70, 55, 35, 255),
            1 => new Color32(0, 105, 50, 255),
            2 => new Color32(15, 60, 160, 255),
            3 => new Color32(150, 20, 165, 255),
            4 => new Color32(190, 80, 25, 255),
            5 => new Color32(150, 10, 5, 255),
            _ => DefaultGameSettings.DefaultFlagColor,
        };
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
        LastUnitLevel = new int[Player.Instance.UnitLevel.Length];
    }
}
