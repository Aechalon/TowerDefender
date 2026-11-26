using UnityEngine;
using System.Collections;

public class LevelSpawner : MonoBehaviour
{
    public static int BaseCountdown = 30;
    public static LevelSpawner Instance;
    [SerializeField] private int _prepTimeIncrease = 2;
    [SerializeField] private Vector2 _xRandomOffset = new Vector2(-3f, -1f);
    [SerializeField] private Vector2 _zRandomOffset = new Vector2(-7f, 7f);
    [SerializeField] private GameObject _spawnPoint;

    public Transform SpawnPoint => _spawnPoint != null ? _spawnPoint.transform : null;
    public Wave[] Waves { get; private set; }
    public WaveGenerator WaveGenerator { get; private set; }
    private Coroutine startWaveCoroutine;
    private Coroutine currentWaveSpawn;
    private Coroutine countdownCoroutine;
    public Level CurrentLevel { get; private set; }
    public int Countdown;
    public int TotalMobs { get; private set; }
    public int TotalWaves { get; private set; }
    public int TotalWaveMobs;
    public bool StopWave;

    private void Awake()  
    {
        Instance = this;
#if UNITY_EDITOR
        BaseCountdown = 500;
#endif
        WaveGenerator = GetComponent<WaveGenerator>();

    }

    private void Start()
    {
        // Get the level
        // int level = Player.Instance.CurrentLevel > LevelManager.Instance.GetLevelList().Length - 1 ? 0 : Player.Instance.CurrentLevel;
        CurrentLevel = LevelManager.Instance.CurrentLevel;
        WaveGenerator.SetLevel(CurrentLevel);

        // Generate waves first
        if (CurrentLevel.GenerateWavesAutomatically)
            Waves = WaveGenerator.GenerateWaves(CurrentLevel);
        else
            Waves = CurrentLevel.EnemyWave;

        // Calculate initial pool size based on first wave only
        int initialPoolSize = Waves[0].Mobs.Length;

        // Initialize pool with just enough for the first wave plus a small buffer
        MobPool.Instance.InitializePools(
            WaveGenerator.GetMobPrefabs(),
            initialPoolSize + 5  // First wave size plus small buffer
        );

        Countdown = BaseCountdown;
        TotalWaves = Player.Instance.CurrentWave;
        UIHandler.Instance.GetButton(UIContent.Content.Speed).ButtonComponent.interactable = false;
        startWaveCoroutine = StartCoroutine(StartWave());
    }
    public void PlayerReady()
    {
        Countdown = 0;
    }
    public void StopWaveSpawn()
    {
        StopWave = true;
        // Clean up coroutines
        if (startWaveCoroutine != null)
        {
            StopCoroutine(startWaveCoroutine);
            startWaveCoroutine = null;
        }
        if (currentWaveSpawn != null)
        {
            StopCoroutine(currentWaveSpawn);
            currentWaveSpawn = null;
        }
        if (countdownCoroutine != null)
        {
            StopCoroutine(countdownCoroutine);
            countdownCoroutine = null;
        }
    }

    private IEnumerator StartWave()
    {
        try
        {
            TotalMobs = 0;
            foreach (Wave wave in Waves)
                foreach (Mob mob in wave.Mobs)
                    TotalMobs++;

            while (Countdown > 0 && !StopWave)
            {
                Countdown -= 1;
                if (Countdown < 11)
                    GameSceneManager.Instance.TextCountdown.text = Countdown.ToString();
                yield return WaitCache.Seconds(1);
            }
            UIHandler.Instance.GetButton(UIContent.Content.Speed).ButtonComponent.interactable = true;
            GameStatePanel.Instance.DisplayMessage("Wave Start");

            while (TotalWaves < Waves.Length && !StopWave)
            {
                OnWaveStart();

                if (GameManager.Instance.GameOver) yield break;

                if (currentWaveSpawn != null)
                {
                    StopCoroutine(currentWaveSpawn);
                    currentWaveSpawn = null;
                }

                OnWave();

                yield return new WaitUntil(() =>
                    LevelManager.Instance.MobsKilled + LevelManager.Instance.MobsDied >= TotalWaveMobs);

                OnWaveEnd();

                if (GameManager.Instance.GameOver) yield break;

                yield return new WaitForSecondsRealtime(3);

                GameStatePanel.Instance.DisplayMessage("Preparation");
                GameSceneManager.Instance.SetPlayerReady(false);

                while (Countdown > 0 && !StopWave)
                {
                    Countdown -= 1;
                    if (Countdown < 11)
                        GameSceneManager.Instance.TextCountdown.text = Countdown.ToString();
                    yield return new WaitUntil(() => !GameManager.Instance.GamePause);
                    yield return WaitCache.Seconds(1);
                }
                if (GameManager.Instance.GameOver) yield break;
                GameStatePanel.Instance.DisplayMessage("Wave Start");
            }
            if (GameManager.Instance.GameOver) yield break;

            OnLevelClear();
        }
        finally
        {
            startWaveCoroutine = null;
        }
    }

    private IEnumerator SpawnWave()
    {
        if (TotalWaves - 1 < 0 || TotalWaves - 1 >= Waves.Length || StopWave)
        {
            currentWaveSpawn = null;
            yield break;
        }

        int currentWaveIndex = TotalWaves - 1;
        int mobCount = 0;
        LevelManager.Instance.ResetCount();
        Wave currentWave = Waves[currentWaveIndex];

        // Spawn mobs
        for (int i = 0; i < currentWave.Mobs.Length && !StopWave; i++)
        {
            Vector3 chaoticOffset = new Vector3(
                Random.Range(_xRandomOffset.x, _xRandomOffset.y), 0,
                Random.Range(_zRandomOffset.x, _zRandomOffset.y));
            Vector3 spawnPosition = _spawnPoint.transform.position + chaoticOffset;

            Mob mobPrefab = currentWave.Mobs[i];
            Mob spawnedMob = null;
            
            // Handle async mob spawning
            var getMobTask = MobPool.Instance.GetMob(mobPrefab.Stats.Type, spawnPosition, Quaternion.identity);
            
            while (!getMobTask.IsCompleted)
            {
                if (StopWave) yield break;
                yield return null;
            }

            try
            {
                if (getMobTask.IsFaulted)
                {
                    Debug.LogError($"Failed to spawn mob: {getMobTask.Exception}");
                    continue;
                }

                spawnedMob = getMobTask.Result;
                if (spawnedMob == null)
                {
                    Debug.LogError("Failed to spawn mob: null result");
                    continue;
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Error spawning mob {i}: {e}");
                continue;
            }

            mobCount++;
            
            // Handle group spawning
            if (CurrentLevel.NumberOfEnemyPerGroup > 0)
            {
                if (mobCount >= CurrentLevel.NumberOfEnemyPerGroup)
                {
                    yield return WaitCache.Seconds(CurrentLevel.TimeToNextGroup);
                    mobCount = 0;
                }
            }
            else
            {
                yield return WaitCache.Seconds(CurrentLevel.TimeToNextEnemy);
                mobCount = 0;
            }
        }

        currentWaveSpawn = null;
    }

    private void OnWaveStart()
    {
        GameSceneManager.Instance.CancelHandler();
        GameSceneManager.Instance.SetWallMountPanel(false);
        GameSceneManager.Instance.OpenCastleHandler(false);
        Player.Instance.SetPlayerOnMenu(false);
        GameSceneManager.Instance.TextCountdown.text = string.Empty;
        GameSceneManager.Instance.SetPlayerReady(true);
        AudioManager.Instance.OnIdle(false);
        AudioManager.Instance.Play("BattleHorn");
    }
    private void OnWave()
    {
        currentWaveSpawn = StartCoroutine(SpawnWave());
        TotalWaveMobs = Waves[TotalWaves - 1].Mobs.Length;
    }
    private void OnWaveEnd()
    {
        if (currentWaveSpawn != null)
        {
            StopCoroutine(currentWaveSpawn);
            currentWaveSpawn = null;
        }

        TotalWaves += 1;
        Player.Instance.CurrentWave = TotalWaves;
        UIHandler.Instance.GetText(UIContent.Content.Wave).RefreshText();
        if (TotalWaves >= Waves.Length)
        {
            GameManager.Instance.SetLevelClear();
            StopWaveSpawn();
        }

        GameStatePanel.Instance.DisplayMessage("Next Wave");
        LevelManager.Instance.GetEndBattleData();
        LevelManager.Instance.ResetCount();
        AudioManager.Instance.OnIdle(true);
        Countdown = BaseCountdown + (_prepTimeIncrease * TotalWaves);
    }
    private void OnLevelClear()
    {
        GameManager.Instance.SetLevelClear();
        Countdown = 30;
        GameSceneManager.Instance.TextCountdown.text = string.Empty;
        StopWave = false;
    }

    private void OnDisable()
    {
        StopWaveSpawn();
    }
}

[System.Serializable]
public class Wave
{
    public Mob[] Mobs;

}