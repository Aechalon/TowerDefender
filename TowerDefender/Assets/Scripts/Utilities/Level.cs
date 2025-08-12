using UnityEngine;
[CreateAssetMenu(fileName ="Level", menuName ="Level/CreateLevel", order = 1)]
public class Level : ScriptableObject
{
    public bool GenerateWavesAutomatically = false;
    public string LevelName = "HomelandInvasion";
    public int LevelIndex = 1;
    public int Star = 0;
    public bool HasGold = false;
    public bool HasMats = false;
    public float Difficulty = .1f;
    public int NumberOfWaves = 60;
    public int MaxMobsPerWave = 40;
    public float MobIncreasePerWave = 4.5f;
    public float TimeToNextEnemy = 1;
    public float TimeToNextGroup = 2;
    public float NumberOfEnemyPerGroup = 0;
    public float TimeToNextWave = 60;
    public Mob[] MobPrefabs;
    public Wave[] EnemyWave;
    public Path LevelPath = Path.Right;
    public enum Path { Up, Down, Left, Right, None }
}
