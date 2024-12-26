using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class LevelSpawner : MonoBehaviour
{
    public static int BaseCountdown = 30;
    public static LevelSpawner Instance;
    [SerializeField] private int _currentLevel;
  
    [SerializeField] private GameObject _spawnPoint;

    public Wave[] Waves;
    public Level CurrentLevel {  get; private set; }
    public int  Countdown;
    public int CurrentWaveIndex { get; private set; }
    public int TotalMobs { get; private set; }
    public int TotalWaves { get; private set; }
    public int TotalWaveMobs;
    private void Start()
    {     
        Instance = this; 
        CurrentLevel = LevelManager.Instance.GetLevel(_currentLevel);
        Countdown = BaseCountdown;
        TotalWaves = Player.Instance.CurrentWave;
        StartCoroutine(StartWave());
    }
    public void PlayerReady()
    {   
        GameSceneManager.Instance.SetPlayerReady(true);
        Countdown = 0;
    }

    private IEnumerator StartWave()
    {
        TotalMobs = 0;
        foreach (Wave wave in Waves)
            foreach (Mob mob in wave.Mobs)
                TotalMobs++;

        while (Countdown > 0)
        {
            Countdown -= 1;
            if (Countdown < 11)
                GameSceneManager.Instance.TextCountdown.text = Countdown.ToString();
            yield return new WaitForSeconds(1);

        }
        GameStatePanel.Instance.DisplayMessage("Wave Start");
        while (TotalWaves < Waves.Length)
        {
            GameSceneManager.Instance.OpenHandler(null, false);
            Player.Instance.SetPlayerOnMenu(false);
            GameSceneManager.Instance.TextCountdown.text = string.Empty;
            GameSceneManager.Instance.SetPlayerReady(true);
    
            StartCoroutine(SpawnWave());      
            TotalWaves += 1;
            Player.Instance.CurrentWave = TotalWaves;
            Player.Instance.WaveText.RefreshText();
            yield return new WaitUntil(() => LevelManager.Instance.MobsKilled >= TotalWaveMobs ||
            LevelManager.Instance.MobsDied >= TotalWaveMobs);
            Countdown = BaseCountdown;
            GameStatePanel.Instance.DisplayMessage("Preparation");
            Player.Instance.SaveData();
            GameSceneManager.Instance.SetPlayerReady(false);
            while (Countdown > 0)
            {
                Countdown -= 1;
                if (Countdown < 11)
                    GameSceneManager.Instance.TextCountdown.text = Countdown.ToString();
                yield return new WaitForSeconds(1);
            }         
            GameStatePanel.Instance.DisplayMessage("Next Wave");
        }
        if(LevelManager.Instance.MobsKilled >= TotalMobs)
        {
            LevelManager.Instance.LevelComplete();
            GameSceneManager.Instance.SuccessPanel.SetActive(true);
            GameSceneManager.Instance.SetPlayerReady(false);
            yield break;
        }
    }

    private IEnumerator SpawnWave()
    {
        if (CurrentWaveIndex < Waves.Length)
        {
            TotalWaveMobs = 0;
            LevelManager.Instance.MobsKilled = 0;
            LevelManager.Instance.MobsDied = 0;
            for (int i = 0; i < Waves[CurrentWaveIndex].Mobs.Length; i++)
            {
                Vector3 chaoticOffset = new Vector3(Random.Range(-3, 1), 0, Random.Range(-.7f, .7f));
                
                Mob mob = Instantiate(Waves[CurrentWaveIndex].Mobs[i],
                    _spawnPoint.transform.position + chaoticOffset, Quaternion.identity).GetComponent<Mob>();
                TotalWaveMobs += 1; 
                yield return new WaitForSeconds(CurrentLevel.TimeToNextEnemy);
            }
        }
    }
}

[System.Serializable]
public class Wave
{
    public Mob[] Mobs;

}