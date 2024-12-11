using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    static public Player Instance { get; private set; }

    public int PlayerID;
    public GateUnit[] OwnedGateUnit = new GateUnit[4];
    public int[] UnitLevel;
    public int OwnedGold = 0;
    public int CurrentWave = 0;
    public int GetUnitLevel(UnitLevelType type) => UnitLevel[(int)type];
  
    public void ModifyUnitLevel(UnitLevelType type, int level) => UnitLevel[(int)type] = level;   
    public void AddCoin(int coin) => OwnedGold += coin;
    public bool PurchaseUnit(int gateID, int unitType)
    {
        int cost = GetUnitCost(unitType);
        if (OwnedGold < cost) return false;
        OwnedGold -= cost;
        switch (unitType)
        {
            case 0:
                OwnedGateUnit[gateID].Archers += 1;
                break;
            case 1:
                OwnedGateUnit[gateID].Cannons += 1;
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


    public void AssignToGate(int gateID, int totalArchers, int totalCannons, Hero.GateHero hero)
    {
        GateUnit stationedUnits = new GateUnit
        {
            Archers = totalArchers,
            Cannons = totalCannons,
            GateHero = hero
        };
        OwnedGateUnit[gateID] = stationedUnits;
    }

    public bool LoadData()
    {
        Player playerData = SaveManager.LoadData();
        if(playerData != null)
        {
            OwnedGold = playerData.OwnedGold;
            CurrentWave = playerData.CurrentWave;
            OwnedGateUnit = playerData.OwnedGateUnit;
            UnitLevel = playerData.UnitLevel; 
            return true;
        }
        return false;
    }
    public void SaveData()
    {
        SaveManager.SaveData(this);
    }

    private void Awake()
    {
        Player.Instance = this;
        UnitLevel = new int[7] { 1,1, 1, 1, 1, 1, 1 };
        if (!LoadData()) SaveData();
    }

}
[Serializable]
public class GateUnit
{
    public int Archers = 0;
    public int Cannons = 0;
    public float GateReloadSpeed = .3f;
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

