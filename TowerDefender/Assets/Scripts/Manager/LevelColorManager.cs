
using System;
using System.Linq;
using UnityEngine;

public class LevelColorManager : MonoBehaviour
{
    public static int[] TargetLevel = {4,8,12,16,20,24};
    public static LevelColorManager Instance;
    public Color32 CurrentLevelColor {  get; private set; }
    private int _colorIncreaseRate = 40;
    private int _currentLevel;

    public Color32 GetLevelColor(int level)
    {
        if (level <= 1)
        {
            CurrentLevelColor = new Color32(234, 83, 83, 255);
            return CurrentLevelColor = GetTargetColor(-1);
        }
        for (int i = 0; i < TargetLevel.Length; i++)
            if (level > TargetLevel[i])
                CurrentLevelColor = GetTargetColor(TargetLevel[i]);   
        return CurrentLevelColor;
     }

    public Color32 ColorLevelIncrease(Color targetColor)
    {
        Color32 newColor = new Color(
            CurrentLevelColor.r > targetColor.r ?
            CurrentLevelColor.r - _colorIncreaseRate : CurrentLevelColor.r + _colorIncreaseRate,
            CurrentLevelColor.g > targetColor.g ? 
            CurrentLevelColor.g - _colorIncreaseRate : CurrentLevelColor.g + _colorIncreaseRate,
            CurrentLevelColor.b > targetColor.b ? 
            CurrentLevelColor.b - _colorIncreaseRate : CurrentLevelColor.b + _colorIncreaseRate);

        return newColor;
    }


    public Color32 GetTargetColor(int level)
    {
        return level switch
        {
            4 => new Color32(195, 255, 0, 255),
            8 => new Color32(0, 165, 255, 255),
            12 => new Color32(165, 0, 255, 255),
            16 => new Color32(255, 0, 110, 255),
            20 => new Color32(255, 0, 150, 255),
            24 => new Color32(0, 195, 255, 255),
            _ => CurrentLevelColor,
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
}
