using System;
using System.Collections.Generic;
using UnityEngine;

public static class SaveManager
{
    private const string OwnedCoinKey = "OwnedCoin_KEY";
    private const string CurrentWaveKey = "CurrentWave_KEY";
    private const string OwnedUnitsKey = "OwnedUnits_KEY";
    private const string ArcherHeroDataName = "ARCH"; 
    private const string BomberHeroDataName = "BOMB"; 
    private const string HealerHeroDataName = "HEAL"; 
    private const string NoHeroDataName = "EMPT"; 
    static int OwnedCoin = 0;
    static int CurrentWave = 0;
    static string OwnedUnit;

    public static void SaveData(Player player)
    {
        OwnedCoin = player.OwnedCoin;
        CurrentWave = player.CurrentWave;
        OwnedUnit = ConvertUnitToStringData(player.SavedGateUnit);
        PlayerPrefs.SetInt(OwnedCoinKey, OwnedCoin);
        PlayerPrefs.SetInt(CurrentWaveKey, CurrentWave);
        PlayerPrefs.SetString(OwnedUnitsKey, OwnedUnit);
        PlayerPrefs.Save();
    }

    public static Player LoadData()
    {
        if(!PlayerPrefs.HasKey(OwnedCoinKey))
            return null;
        Player playerData = new Player
        {
            OwnedCoin = PlayerPrefs.GetInt(OwnedCoinKey),
            CurrentWave = PlayerPrefs.GetInt(CurrentWaveKey),
            SavedGateUnit = ConvertStringDataToUnit(PlayerPrefs.GetString(OwnedUnitsKey))
        };
        return playerData;
     
    }

    private static string ConvertUnitToStringData(GateUnit[] loadUnit)
    {
        string UnitStringData = string.Empty;
        for (int i = 0; i < loadUnit.Length; i++)
        {
            UnitStringData += i.ToString() +
            loadUnit[i].Archers.ToString("000") +
            loadUnit[i].Cannons.ToString("000") +
            HeroToDataVal[loadUnit[i].GateHero] + ", \n";
        }
        Debug.Log("Converted UnitData:" + UnitStringData);
        return UnitStringData;
    }
    private static GateUnit[] ConvertStringDataToUnit(string stringData)
    {
        string stringDataRemovedSpace = stringData.Replace(" ", string.Empty);
        string stringDataRaw = RemoveLineEndings(stringDataRemovedSpace);
        string[] stringDataVal = stringDataRaw.Split(",");
        Debug.Log("Converted StringData:" + stringDataRaw);
        GateUnit[] newGateUnit = new GateUnit[4];

        for(int i = 0; i < newGateUnit.Length; i++)
        {
            int gateID = int.Parse(stringDataVal[i].Substring(0, 1));
            GateUnit savedGateUnit = new GateUnit
            {
                Archers = int.Parse(stringDataVal[i].Substring(1, 3)),
                Cannons = int.Parse(stringDataVal[i].Substring(4, 3)),
                GateHero = DataValToHero[stringDataVal[i].Substring(7, 4)]
            };
            newGateUnit[gateID] = savedGateUnit;
        }
        return newGateUnit;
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


}
