using UnityEngine;
using System.Collections.Generic;

public class WaveGenerator : MonoBehaviour
{
    [SerializeField] private Mob[] mobPrefabs; // Assign your mob prefabs in the inspector
                                               // Add these configuration variables
    [Header("Wave Configuration")]
    [SerializeField] private int baseMobCount = 20;              // Starting number of mobs
    [SerializeField] private float difficultyScaling = 0.1f;    // How much difficulty increases per wave

    [Header("Boss Configuration")]
    [SerializeField] private bool includeBossInWaves = true;
    [SerializeField] private int bossSpawnInterval = 5;  // Spawn boss every X waves
    [SerializeField] private float bossHealthMultiplier = 2f;  // Boss health multiplier
    [SerializeField] private int minMobsWithBoss = 10;  // Minimum regular mobs with boss
    [SerializeField] private int maxBossesPerWave = 2;  // Maximum number of bosses that can appear in a wave

    [Header("Mob Variety")]
    [SerializeField] private int maxMobTypesPerWave = 3;  // Maximum different types of regular mobs per wave
    [SerializeField] private float eliteMobChance = 0.2f; // Chance for stronger mob variants

    public void Start()
    {
        difficultyScaling = LevelManager.Instance.CurrentLevel.Difficulty;
        Mob[] levelMobs = LevelManager.Instance.CurrentLevel.MobPrefabs;
        if (levelMobs.Length < 1) return;
        mobPrefabs = levelMobs;
    }
    public Wave[] GenerateWaves(Level levelData)
    {
        Wave[] waves = new Wave[levelData.NumberOfWaves];

        for (int waveIndex = 0; waveIndex < levelData.NumberOfWaves; waveIndex++)
        {
            float difficultyMultiplier = 1f + (waveIndex * difficultyScaling);
            
            // Calculate base mob count and clamp it to MaxMobsPerWave
            int mobCount = Mathf.Min(
                Mathf.RoundToInt(baseMobCount + (waveIndex * levelData.MobIncreasePerWave) * difficultyMultiplier),
                levelData.MaxMobsPerWave
            );
            
            List<Mob> waveMobs = new List<Mob>();

            // Check if this wave should include a boss
            bool isBossWave = includeBossInWaves && (waveIndex + 1) % bossSpawnInterval == 0;
       
            // Handle boss wave generation
            if (isBossWave)
            {
                mobCount = Mathf.Max(mobCount, minMobsWithBoss);
                
                // Determine number of bosses for this wave
                int bossCount = Mathf.Min(
                    Random.Range(1, maxBossesPerWave + 1),
                    GetAvailableBossCount()
                );

                // Add bosses without duplicates
                List<Mob> availableBosses = GetAvailableBosses();
                for (int i = 0; i < bossCount && availableBosses.Count > 0; i++)
                {
                    int randomIndex = Random.Range(0, availableBosses.Count);
                    Mob bossMob = availableBosses[randomIndex];
                    
                    if (bossMob != null)
                    {
                        // Scale boss stats based on wave number
                        Entity boss = bossMob.Stats;
                        boss.Health = Mathf.RoundToInt(boss.Health * 
                            bossHealthMultiplier * (1 + waveIndex * 0.1f));
                        waveMobs.Add(bossMob);
                    }
                    
                    availableBosses.RemoveAt(randomIndex);
                }
            }

            // Select mob types for this wave
            List<Mob.MobType> selectedMobTypes = SelectMobTypesForWave();

            // Generate regular mobs for the wave
            for (int mobIndex = 0; mobIndex < mobCount; mobIndex++)
            {
                // Randomly select from the wave's mob types
                Mob.MobType selectedType = selectedMobTypes[Random.Range(0, selectedMobTypes.Count)];
                
                // Chance for elite variant
                bool isElite = Random.value < eliteMobChance;
                
                Mob selectedMob = GetMobOfType((int)selectedType);
                if (selectedMob != null)
                {
                    if (isElite)
                    {
                        // Enhance elite mob stats
                        Entity eliteStats = selectedMob.Stats;
                        eliteStats.Health = Mathf.RoundToInt(eliteStats.Health * 1.5f);
                        eliteStats.Damage = Mathf.RoundToInt(eliteStats.Damage * 1.3f);
                    }
                    waveMobs.Add(selectedMob);
                }
            }

            waves[waveIndex] = new Wave { Mobs = waveMobs.ToArray() };
        }

        return waves;
    }

    private List<Mob.MobType> SelectMobTypesForWave()
    {
        List<Mob.MobType> availableTypes = new List<Mob.MobType>
        {
            Mob.MobType.Swordsman,
            Mob.MobType.Archer,
            Mob.MobType.Tank,
            Mob.MobType.Wizard
        };

        int typesToSelect = Mathf.Min(maxMobTypesPerWave, availableTypes.Count);
        List<Mob.MobType> selectedTypes = new List<Mob.MobType>();

        for (int i = 0; i < typesToSelect; i++)
        {
            int randomIndex = Random.Range(0, availableTypes.Count);
            selectedTypes.Add(availableTypes[randomIndex]);
            availableTypes.RemoveAt(randomIndex);
        }

        return selectedTypes;
    }

    private List<Mob> GetAvailableBosses()
    {
        List<Mob> bosses = new List<Mob>();
        foreach (Mob mob in mobPrefabs)
        {
            if (mob.Stats.Type == Mob.MobType.Boss)
            {
                bosses.Add(mob);
            }
        }
        return bosses;
    }

    private int GetAvailableBossCount()
    {
        return GetAvailableBosses().Count;
    }

    private Mob GetMobOfType(int mobIndex)
    {
        foreach (Mob mob in mobPrefabs)
        {
            if ((int)mob.GetComponent<Mob>().Stats.Type == mobIndex)
                return mob;
        }
        return null;
    }

    public Mob[] GetMobPrefabs()
    {
        return mobPrefabs;
    }
}