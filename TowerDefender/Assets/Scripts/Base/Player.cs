using System;
using UnityEngine;

public class Player : MonoBehaviour
{

    static public Player Instance { get; private set; }
    public GateUnit[] SavedGateUnit = new GateUnit[4]; 
    public int OwnedCoin = 0;
    public int CurrentWave = 0;

    public void AddCoin(int coin) => OwnedCoin += coin;
    
    public void PurchaseUnit(int cost) => OwnedCoin -= cost;

    public void AssignToGate(int gateID, int totalArchers, int totalCannons, Hero.GateHero hero)
    {
        GateUnit stationedUnits = new GateUnit
        {
            Archers = totalArchers,
            Cannons = totalCannons,
            GateHero = hero
        };
        SavedGateUnit[gateID] = stationedUnits;
    }


    public bool LoadData()
    {
        Player playerData = SaveManager.LoadData();
        if(playerData != null)
        {
            OwnedCoin = playerData.OwnedCoin;
            CurrentWave = playerData.CurrentWave;
            SavedGateUnit = playerData.SavedGateUnit;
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
        if(!LoadData()) SaveData();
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

