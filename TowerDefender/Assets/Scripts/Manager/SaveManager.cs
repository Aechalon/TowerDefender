using System;
using System.Collections.Generic;
using UnityEngine;

public static class SaveManager
{
    private const string PlayerIDKey = "PlayerID_KEY";
    private const string OwnedGoldKey = "OwnedGold_KEY";
    private const string CurrentWaveKey = "CurrentWave_KEY";
    private const string LevelColorKey = "LevelColor_KEY";
    private const string UnitKey = "Unit_KEY";
    private const string UnitLevelKey = "UnitLevel_KEY";
    private const string ArcherHeroDataName = "ARCH"; 
    private const string BomberHeroDataName = "BOMB"; 
    private const string HealerHeroDataName = "HEAL"; 
    private const string NoHeroDataName = "EMPT";
    private const string SettingsKey = "Settings_KEY";
    private const string PanSpeedKey = "PanSpeed_KEY";
    private const string ZoomSpeedKey = "ZoomSpeed_KEY";
    private const string BGMVolumeKey = "BGMVolume_KEY";
    private const string SFXVolumeKey = "SFXVolume_KEY";

    public static void SaveData(Player player)
    {      
        PlayerPrefs.SetString(PlayerIDKey, (Player.Instance.PlayerID +=
           Player.Instance.PlayerID == -1 ? 1 : 0 ).ToString());
        PlayerPrefs.SetInt(OwnedGoldKey, player.OwnedGold);
        PlayerPrefs.SetInt(CurrentWaveKey, player.CurrentWave);
        PlayerPrefs.SetString(UnitLevelKey, ConvertUnitLevelToStringData(player.UnitLevel));
        PlayerPrefs.SetString(UnitKey, ConvertUnitToStringData(player.OwnedGateUnit));
        PlayerPrefs.SetInt(SettingsKey, player.SettingsChanged ? 1 : 0);
        PlayerPrefs.SetInt(PanSpeedKey, player.PanSpeed);
        PlayerPrefs.SetInt(ZoomSpeedKey, player.ZoomSpeed);
        PlayerPrefs.SetFloat(BGMVolumeKey, player.BGM);
        PlayerPrefs.SetFloat(SFXVolumeKey, player.SFX);
        PlayerPrefs.Save();
    }

    public static Player LoadData()
    {
        if(!PlayerPrefs.HasKey(PlayerIDKey)) return null;
        Player.Instance.PlayerID = int.Parse(PlayerPrefs.GetString(PlayerIDKey));
        return new Player
        {
            PlayerID = int.Parse(PlayerPrefs.GetString(PlayerIDKey)),
            OwnedGold = PlayerPrefs.GetInt(OwnedGoldKey),
            CurrentWave = PlayerPrefs.GetInt(CurrentWaveKey),
            OwnedGateUnit = ConvertStringDataToUnit(PlayerPrefs.GetString(UnitKey)),
            UnitLevel = ConvertStringDataToUnitLevel(PlayerPrefs.GetString(UnitLevelKey)),
            SettingsChanged = PlayerPrefs.GetInt(SettingsKey) == 1,
            PanSpeed = PlayerPrefs.GetInt(PanSpeedKey),
            ZoomSpeed = PlayerPrefs.GetInt(ZoomSpeedKey),
            BGM = PlayerPrefs.GetFloat(BGMVolumeKey),
            SFX = PlayerPrefs.GetFloat(SFXVolumeKey),
        };
     
    }

    #region "String Data Conversion Process"

    private static string ConvertUnitLevelToStringData(int[] unitLevel)
    {
        string UnitLevelStringData = string.Empty;
        for (int i = 0; i < unitLevel.Length; i++)
            UnitLevelStringData += unitLevel[i].ToString() + ",";
    
        return UnitLevelStringData;
    }

    private static string ConvertUnitToStringData(GateUnit[] loadUnit)
    {
        string UnitStringData = string.Empty;
        for (int i = 0; i < loadUnit.Length; i++)
        {
            UnitStringData += loadUnit[i].GateID.ToString() +
            loadUnit[i].Archers.ToString("000") +
            loadUnit[i].Cannons.ToString("000") +
            HeroToDataVal[loadUnit[i].GateHero] +
            loadUnit[i].GateHealth.ToString("000") +
            loadUnit[i].GateMaxHealth.ToString("000") + ", \n";
        }
        return UnitStringData;
    }
    private static GateUnit[] ConvertStringDataToUnit(string stringData)
    {
        string stringDataRemovedSpaces = stringData.Replace(" ", string.Empty);
        string stringDataRaw = RemoveLineEndings(stringDataRemovedSpaces);
        string[] stringDataVal = stringDataRaw.Split(",");
        GateUnit[] newGateUnit = new GateUnit[4];

        for (int i = 0; i < newGateUnit.Length; i++)
        {
            GateUnit savedGateUnit = new GateUnit
            {
                GateID = int.Parse(stringDataVal[i].Substring(0, 1)),
                Archers = int.Parse(stringDataVal[i].Substring(1, 3)),
                Cannons = int.Parse(stringDataVal[i].Substring(4, 3)),
                GateHero = DataValToHero[stringDataVal[i].Substring(7, 4)],
                GateHealth = int.Parse(stringDataVal[i].Substring(11, 3)),
                GateMaxHealth = int.Parse(stringDataVal[i].Substring(14, 3)),
            };
            newGateUnit[i] = savedGateUnit;
        }
        return newGateUnit;
    }
    private static int[] ConvertStringDataToUnitLevel(string stringData)
    {
        string stringDataRemoveSpaces = stringData.Replace(" ", string.Empty);
        string[] stringDataVal = stringDataRemoveSpaces.Split(",");
        int[] newUnitLevel = new int[7];

        for (int i = 0; i < newUnitLevel.Length; i++)
            newUnitLevel[i] = int.Parse(stringDataVal[i]);
        return newUnitLevel;
    }

    private static string ConvertArrToString(int[] colorArray)
    {
        string levelColor = string.Empty;
        for (int i = 0; i < colorArray.Length; i++)
            levelColor += colorArray[i];
        return levelColor;
    }
    

    private static Dictionary<Hero.GateHero, string> HeroToDataVal = new Dictionary<Hero.GateHero, string>()
    {
        {Hero.GateHero.ArcherHero, ArcherHeroDataName },
        {Hero.GateHero.BomberHero, BomberHeroDataName },
        {Hero.GateHero.HealerHero, HealerHeroDataName },
        {Hero.GateHero.Empty, NoHeroDataName },
    };
    private static Dictionary<string, Hero.GateHero> DataValToHero = new Dictionary<string, Hero.GateHero>()
    {
        {ArcherHeroDataName, Hero.GateHero.ArcherHero },
        {BomberHeroDataName, Hero.GateHero.BomberHero },
        {HealerHeroDataName, Hero.GateHero.HealerHero },
        {NoHeroDataName, Hero.GateHero.Empty },
    };

    private static string RemoveLineEndings(string value)
    {
        if (String.IsNullOrEmpty(value))
        {
            return value;
        }
        string lineSeparator = ((char)0x2028).ToString();
        string paragraphSeparator = ((char)0x2029).ToString();

        return value.Replace("\r\n", string.Empty)
                    .Replace("\n", string.Empty)
                    .Replace("\r", string.Empty)
                    .Replace(lineSeparator, string.Empty)
                    .Replace(paragraphSeparator, string.Empty);
    }


    #endregion


}
