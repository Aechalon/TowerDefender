using System.Collections.Generic;
using System;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public World[] WorldData { get; private set; }
    [SerializeField] private Level[] Level;

    private string _levelPath = "Data/Level";

    public static LevelManager Instance;
    public Level CurrentLevel;
    public int TotalMobsKilled {  get; private set; }
    public int TotalMobsDied {  get; private set; }
    public int GoldEarned {  get; private set; }
    public int MobsKilled {  get; private set; }
    public int MobsDied {  get; private set; }
    public int Score {  get; private set; }
    public int[] MobCount { get; private set; }
    public int[] MobType {  get; private set; }

    private void Awake()
    {
        #region Singleton
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
            Destroy(gameObject);

        #endregion
        var maxMobType = Enum.GetNames(typeof(Mob.MobType)).Length;
        MobType = new int[maxMobType];
        MobCount = new int[maxMobType];
        WorldData = new World[Level.Length];
    }

    public void SetWorldData(World[] worldData) => WorldData = worldData;   

    public Level[] GetLevelList() => Level;
    public Level GetLevel(int level) => Level[level];

    public void ResetCount()
    {
        MobsDied = 0;
        MobsKilled = 0;
        GoldEarned = 0;
    }
    public void ResetAllCount()
    {
        MobsDied = 0;
        MobsKilled = 0;
        GoldEarned = 0;
        TotalMobsDied = 0;
        TotalMobsKilled = 0;
    }
    public void GetEndBattleData()
    {
        Player.Instance.PlayerGold.AddGold(GoldEarned);
        UIHandler.Instance.GetText(UIContent.Content.Gold).RefreshText();
    }

    public void MobKilled(Mob.MobType type)
    {
        int goldValue = (int)type + 1;

        MobCount[(int)type] +=1;
        MobsKilled += 1;
        TotalMobsKilled += 1;
        Player.Instance.Score += ((int)type + 1) *
            DefaultGameSettings.DefaultMobScoreMultiplier;
        GoldEarned += goldValue * 
            DefaultGameSettings.DefaultGoldEarnedMultiplier;
    }
    public void MobDied(Mob.MobType type)
    {
        MobCount[(int)type] += 1;
        MobsDied += 1;
        TotalMobsDied += 1;
    }
    public void LevelOver()
    { 
        ResetAllCount();
    }
}

public class World
{
    public Data[] WorldData;
}
public class Data
{
    public int Map;
    public int Grade;
    public int Level;
    public int Score;
}
[Serializable]
public class GameRecordData
{
    public int pos;
    public string hasNext;
    public int itemsCount;
    public GameRecordItem[] items;
}

[Serializable]
public class GameRecordItem
{
    public string level;
    public string grade;
    public int score;
    public string gameData;
}

[Serializable]
public class GameStageData
{
    public CurrentStage currentStage;
}

[Serializable]
public class CurrentStage
{
    public int index;
    public int currentLevelIndex;
}