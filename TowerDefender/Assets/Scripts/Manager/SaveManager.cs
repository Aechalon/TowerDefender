using System;
using System.Collections.Generic;
using UnityEngine;

public static class SaveManager
{
    private static string PendingLoadData = null;
    private const string ArcherHeroDataName = "ARCH"; 
    private const string BomberHeroDataName = "BOMB"; 
    private const string HealerHeroDataName = "HEAL"; 
    private const string NoHeroDataName = "EMPT";

    public static void Save(Player data)
    {
        try
        {
            PlayerData PlayerData = new PlayerData
            {
                PlayerID = Player.Instance.PlayerID,
                CastleLevel = Player.Instance.CastleLevel,
                Mana = Player.Instance.PlayerMana.Mana,
                Score = Player.Instance.Score,
                GoldAmount = Player.Instance.PlayerGold.Gold,
                CurrentLevel = Player.Instance.CurrentLevel,
                CurrentWave = Player.Instance.CurrentWave,
                SelectedMount = Player.Instance.SelectedMount,
                Star = Player.Instance.Star,
                ArcherMount = Player.Instance.ArcherMount,
                HeroLevel = Player.Instance.HeroLevel,
                GateUnitEntity = ConvertUnitToStringData(Player.Instance.PlayerUnit),
                UnitLevel = Player.Instance.UnitLevel,
                CastleHealth = Player.Instance.CastleHealth,
            };

            string json = JsonUtility.ToJson(PlayerData);
            SaveSystem.Save(json, true);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Error saving game data: {e.Message}");
        }
    }
    public static bool Load(string data)
    {
        if (string.IsNullOrEmpty(data))
            return LoadDefaultData();

        PlayerData playerData = JsonUtility.FromJson<PlayerData>(data);
        if (playerData == null || !IsValidPlayerData(playerData))
            return LoadDefaultData();
    

        if (Player.Instance == null)
        {
            Debug.Log("Player instance not ready. Storing data for later loading.");
            PendingLoadData = data;
            return true;
        }
        ApplyDataToPlayer(playerData);

        return true;
    }

    // Add a new method to check and apply pending data
    public static void CheckPendingData()
    {
        if (!string.IsNullOrEmpty(PendingLoadData) && Player.Instance != null)
        {
            Debug.Log("Applying pending save data");
            Load(PendingLoadData);
            PendingLoadData = null;
        }
    }
    private static void ApplyDataToPlayer(PlayerData playerData)
    {
        if (Player.Instance == null)
        {
            Debug.LogWarning("Cannot apply data: Player.Instance is null");
            return;
        }

        Player.Instance.PlayerID = playerData.PlayerID;
        Player.Instance.CastleLevel = playerData.CastleLevel;
        Player.Instance.PlayerMana.Mana = playerData.Mana;
        Player.Instance.Score = playerData.Score;
        Player.Instance.PlayerGold.Gold = playerData.GoldAmount;
        Player.Instance.CurrentWave = playerData.CurrentWave;
        Player.Instance.CurrentLevel = playerData.CurrentLevel;
        Player.Instance.SelectedMount = playerData.SelectedMount;
        Player.Instance.Star = playerData.Star;
        Player.Instance.ArcherMount = playerData.ArcherMount;
        Player.Instance.HeroLevel = playerData.HeroLevel;
        Player.Instance.PlayerUnit = ConvertStringDataToUnit(playerData.GateUnitEntity);
        Player.Instance.UnitLevel =playerData.UnitLevel;
        Player.Instance.CastleHealth = playerData.CastleHealth;
    }

    private static bool IsValidPlayerData(PlayerData data)
    {
        return data.PlayerID == string.Empty;
    }

    private static bool LoadDefaultData()
    {
        // If Player.Instance doesn't exist yet, just return true
        if (Player.Instance == null)
        {
            Debug.Log("Player instance not ready for default data. Will load later.");
            return true;
        }

        PlayerData defaultData = NewData();

        // Preserve the current PlayerID if it exists
        if (!string.IsNullOrEmpty(Player.Instance.PlayerID))
        {
            defaultData.PlayerID = Player.Instance.PlayerID;
        }

        ApplyDataToPlayer(defaultData);
        return true;
    }

    public static void DeleteSave()
    {
        if (GameClientSDK.Instance != null)
            GameClientSDK.Instance.SetCurrentSaveData(string.Empty);
        
        if (Player.Instance == null) return;

        LoadDefaultData();
        Player.Instance.PlayerID = string.Empty;
    }


    public static PlayerData NewData()
    {
        int[] newArcherMount = new int[DefaultGameSettings.DefaultArcherMount.Length];
        int[] newHeroLevel = new int[DefaultGameSettings.DefaultHeroLevel.Length];
        int[] newUnitLevel = new int[DefaultGameSettings.DefaultUnitLevel.Length];
        
       
        System.Array.Copy(DefaultGameSettings.DefaultArcherMount, newArcherMount, DefaultGameSettings.DefaultArcherMount.Length);
        System.Array.Copy(DefaultGameSettings.DefaultHeroLevel, newHeroLevel, DefaultGameSettings.DefaultHeroLevel.Length);
        System.Array.Copy(DefaultGameSettings.DefaultUnitLevel, newUnitLevel, DefaultGameSettings.DefaultUnitLevel.Length);


        PlayerData playerData = new PlayerData
        {
            PlayerID = string.Empty,
            GoldAmount = DefaultGameSettings.DefaultStartingGold,
            CastleLevel = 1,
            Score = 0,
            Mana = 100, CurrentLevel = 1,
            CurrentWave = 1,
            SelectedMount = DefaultGameSettings.DefaultSelectedMount,
            Star = 0,
            ArcherMount = newArcherMount,
            HeroLevel = newHeroLevel,
            UnitLevel = newUnitLevel,
            GateUnitEntity = ConvertUnitToStringData(DefaultGameSettings.DefaultGateUnit),
            CastleHealth = DefaultGameSettings.DefaultCastleHealth,
        };
        return playerData;
    }


    #region "Read Data Func"


    private static string ConvertUnitToStringData(GateUnitEntity[] loadUnit)
    {
        string UnitStringData = string.Empty;
        for (int i = 0; i < loadUnit.Length; i++)
        {
            UnitStringData += loadUnit[i].GateID.ToString() +
            loadUnit[i].Archers.ToString("000") +
            loadUnit[i].Cannons.ToString("000") +
            HeroToDataVal[loadUnit[i].GateHero] +
            loadUnit[i].GateHealth.ToString("000") +
            loadUnit[i].GateMaxHealth.ToString("000") + ",";
        }
        return UnitStringData;
    }
    private static GateUnitEntity[] ConvertStringDataToUnit(string stringData)
    {
        string stringDataRemovedSpaces = stringData.Replace(" ", string.Empty);
        string stringDataRaw = RemoveLineEndings(stringDataRemovedSpaces);
        string[] stringDataVal = stringDataRaw.Split(",");
        GateUnitEntity[] newGateUnit = new GateUnitEntity[4];

        for (int i = 0; i < newGateUnit.Length; i++)
        {
            GateUnitEntity savedGateUnit = new GateUnitEntity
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


    public class PlayerData
    {
        public string PlayerID;
        public int CastleHealth;
        public int CastleLevel;
        public int Mana;
        public int Score;
        public int GoldAmount;
        public int CurrentWave;
        public int CurrentLevel;
        public int Star;
        public int SelectedMount;
        public string GateUnitEntity;
        public int[] UnitLevel;
        public int[] HeroLevel;
        public int[] ArcherMount;
  


    }

}
