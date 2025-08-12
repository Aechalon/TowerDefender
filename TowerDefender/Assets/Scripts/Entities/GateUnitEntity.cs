using System;
using UnityEngine;

[Serializable]
public class GateUnitEntity 
{
    public int GateID = 0;
    public int GateLevel = 1;
    public int GateHealth = LargeGate.BaseHealth;
    public int GateMaxHealth = LargeGate.BaseHealth;
    public int MaxArchers = 10;
    public int MaxCannons = 2;
    public int Archers = 0;
    public int Cannons = 0;
    public Hero.GateHero GateHero = Hero.GateHero.Empty;
}

public class GateUnit : MonoBehaviour
{
    public GateUnitEntity Stats = new GateUnitEntity();

    #region UnitHandler
    public static int GetUnitLevel(UnitUpgradeType type) => Player.Instance.UnitLevel[(int)type];
    public static int GetHeroLevel(Hero.GateHero hero) => Player.Instance.HeroLevel[(int)hero];
    public static int GetHeroLevel(int i) => Player.Instance.HeroLevel[i];
    public static void ModifyUnitLevel(UnitUpgradeType type, int level) => Player.Instance.UnitLevel[(int)type] = level;

    public static bool PurchaseUnit(int gateID, int unitType, int amount)
    {
        int cost = GetUnitCost(unitType);
        if (Player.Instance.PlayerGold.Gold < cost) return false;
        Player.Instance.PlayerGold.Gold -= cost;
        switch (unitType)
        {
            case 0:
                Player.Instance.PlayerUnit[gateID].Archers = amount;
                break;
            case 1:
                Player.Instance.PlayerUnit[gateID].Cannons = amount;
                break;
        }
        return true;
    }

    public static void AddWallMount(int wallMountID, int mountType)
    {
        switch (mountType)
        {
            case 0:
                Player.Instance.ArcherMount[wallMountID] += 1;
                break;
        }
    }


    public static int GetHeroUpgradeCost(Hero.GateHero hero)
    {
        int costMultiplier = 100;
        int selectedUnitLevel = GetHeroLevel(hero);
        int level = selectedUnitLevel == 0 ? 1 : selectedUnitLevel;
        return (level * level + 1) / 2 * costMultiplier;
    }

    public static int GetUnitUpgradeCost(UnitUpgradeType type)
    {
        int costMultiplier = 100;
        int selectedUnitLevel = GetUnitLevel(type);
        int level = selectedUnitLevel == 0 ? 1 : selectedUnitLevel;
        return (level * level + 1) / 2 * costMultiplier;
    }
    public static int GetGateUpgradeCost(int gateID)
    {
        int costMultiplier = 100;
        int gateLevel = Player.Instance.PlayerUnit[gateID].GateLevel;
        int level = gateLevel == 0 ? 1 : gateLevel;
        return (level * level + 1) / 2 * costMultiplier;
    }

    public static int GetUnitCost(int unitType)
    {
        return unitType switch
        {
            0 => Unit.Archer.BaseCost,
            1 => Unit.Cannon.BaseCost,
            _ => Unit.Archer.BaseCost,
        };
    }

    public static bool UpgradeUnit(UnitUpgradeType type)
    {
        int upgradeCost = GetUnitUpgradeCost(type);
        if (Player.Instance.PlayerGold.Gold < upgradeCost) return false;
        Player.Instance.UnitLevel[(int)type] += 1;
        Player.Instance.RemoveGold(upgradeCost);
        return true;
    }
    public static void UpgradeHero(int[] newHeroLevel)
    {
        for (int i = 0; i < Player.Instance.HeroLevel.Length; i++)
            Player.Instance.HeroLevel[i] += newHeroLevel[i];
    }
    #endregion

    public enum UnitUpgradeType
    {
        ArcherDamage,
        ArcherSpeed,
        CannonDamage,
        CannonSpeed,
        ArcherHeroLevel,
        BomberHeroLevel,
        HealerHeroLevel,
    }
}

