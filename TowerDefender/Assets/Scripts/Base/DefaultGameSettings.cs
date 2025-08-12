using UnityEngine;

public class DefaultGameSettings
{
    public const int DefaultCastleHealth = 100;
    public const int DefaultCastleDamage = 10;
    public const int DefaultStartingGold = 300;
    public const int DefaultGoldEarnedMultiplier = 5;
    public const int DefaultMobScoreMultiplier = 100;
    public const int DefaultGradeMultiplier = 5;
    public const int DefaultPossibleGrade = 60;
    public const int DefaultSelectedMount = 0;
    public const int DefaultPanSpeed = 15;
    public const int DefaultZoomSpeed = 15;
    public const int DefaultBGMVolume = 1;
    public const int DefaultSFXVolume = 1;
    public static readonly int[] DefaultUnitLevel = { 1, 1, 1, 1, 1, 1, 1 };
    public static readonly int[] DefaultArcherMount = new int[5] { 0, 0, 0, 0, 0 };
    public static readonly int[] DefaultHeroLevel = new int[3] { 1, 1, 1 };
    public const float DefaultMana = 100;
    public const float DefaultPassingValue = 1.1f;
    public static readonly Color DefaultFlagColor = new Color32(70, 55, 35, 255);

    public static readonly GateUnitEntity[] DefaultGateUnit = new GateUnitEntity[4]
    {
        new GateUnitEntity()
        {
            GateID = 0,
            GateHealth = 300,
            GateMaxHealth = 300,
            Archers = 0,
            Cannons = 0,
            GateHero = Hero.GateHero.Empty,
        },

        new GateUnitEntity()
        {
            GateID = 1,
            GateHealth = 300,
            GateMaxHealth = 300,
            Archers = 0,
            Cannons = 0,
            GateHero = Hero.GateHero.Empty,
        },
         new GateUnitEntity()
        {
            GateID = 2,
            GateHealth = 300,
            GateMaxHealth = 300,
            Archers = 0,
            Cannons = 0,
            GateHero = Hero.GateHero.Empty,
        },
        new GateUnitEntity()
        {
            GateID = 3,
            GateHealth = 300,
            GateMaxHealth = 300,
            Archers = 0,
            Cannons = 0,
            GateHero = Hero.GateHero.Empty,
        }
    };

}
