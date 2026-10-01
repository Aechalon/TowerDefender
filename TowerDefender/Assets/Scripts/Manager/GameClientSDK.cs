using System;
using System.Runtime.InteropServices;
using UnityEngine;
using static SaveManager;

public class GameClientSDK : MonoBehaviour
{
    public static GameClientSDK Instance { get; private set; }
    private string currentRequestId;
    private int currentLevel;
    public string CurrentSaveData;
    private bool isRequestingNewGame = false;

    [DllImport("__Internal")]
    private static extern float GetDisplayHeight();
    [DllImport("__Internal")]
    private static extern float GetDisplayWidth();
    [DllImport("__Internal")]
    private static extern void SaveGameData(string data);
    [DllImport("__Internal")]
    private static extern void RequestLoadGameRecords();
    [DllImport("__Internal")]
    private static extern void RequestLoadGameData();
    [DllImport("__Internal")]
    private static extern void RequestNewGameFromJS(int level); // Add this line
    [DllImport("__Internal")]
    private static extern void EndGameFromJS(string data);

    public float GetCanvasWidth() => GetDisplayWidth();
    public float GetCanvasHeight() => GetDisplayHeight();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

    }
    public void RequestGameData()
    {
        #if UNITY_WEBGL && !UNITY_EDITOR
        RequestLoadGameData();
        #endif
    }
    public void RequestGameRecord()
    {
        #if UNITY_WEBGL && !UNITY_EDITOR
        RequestLoadGameRecords();
        #endif
    }
    public void LoadGameRecords(string recordsData)
    {
        // No records available: keep default world data so the first level stays playable
        if (string.IsNullOrEmpty(recordsData) || LevelManager.Instance == null) return;

        GameRecordData wrapper;
        try
        {
            wrapper = JsonUtility.FromJson<GameRecordData>(recordsData);
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Invalid game records data, starting fresh: {e.Message}");
            return;
        }

        if (wrapper == null || wrapper.items == null || wrapper.items.Length < 1) return;

        // Create array matching the Level array size
        World[] worldRecords = new World[LevelManager.Instance.GetLevelList().Length];

        // Initialize all worlds with default data, using i+1 for level number
        for (int i = 0; i < worldRecords.Length; i++)
        {
            worldRecords[i] = new World
            {
                WorldData = new Data[]
                {
                    new Data
                    {
                        Map = 0,
                        Grade = 0,
                        Level = i + 1, // Adjust level number to start from 1
                        Score = 0
                    }
                }
            };
        }

        // Update with actual data
        foreach (var item in wrapper.items)
        {
            if (item == null) continue;

            int stageIndex = 0;
            if (!string.IsNullOrEmpty(item.gameData))
            {
                try
                {
                    var gameStageData = JsonUtility.FromJson<GameStageData>(item.gameData);
                    stageIndex = gameStageData?.currentStage?.index ?? 0;
                }
                catch (Exception e)
                {
                    Debug.LogWarning($"Invalid stage data for level {item.level}: {e.Message}");
                }
            }

            if (!int.TryParse(item.level, out int level) || !int.TryParse(item.grade, out int grade))
                continue;

            int levelIndex = level - 1; // Convert to 0-based index
            if (levelIndex >= 0 && levelIndex < worldRecords.Length)
            {
                worldRecords[levelIndex].WorldData[0] = new Data
                {
                    Map = stageIndex,
                    Grade = grade,
                    Level = levelIndex + 1, // Store actual level number (1-based)
                    Score = item.score
                };
            }
        }

        //  Debug.Log($"Setting World Data with {worldRecords.Length} records");
        LevelManager.Instance.SetWorldData(worldRecords);
    }
    public void StartGame(int i)
    {
        RequestNewGame(i);
    }
    public void SaveGame(string stringData, bool manualSave)
    {
        
        // Don't save if we're in the process of loading existing data
        if (!string.IsNullOrEmpty(CurrentSaveData) && isRequestingNewGame && !manualSave)
        {
            Debug.Log("Skipping save while loading existing data");
            return;
        }

        if (string.IsNullOrEmpty(currentRequestId))
        {
            Debug.LogWarning("Attempting to save without RequestID!");
            return;
        }

        if (Player.Instance != null)
            Player.Instance.PlayerID = currentRequestId;
        
        CurrentSaveData = stringData;
        SaveGameData(stringData);
    }

    public void LoadGameData(string stringData)
    {
        CurrentSaveData = stringData;
        SaveManager.Load(stringData);
    }

    public void SetRequestId(string requestData)
    {
        
        string[] parameters = requestData.Split('|');
        string requestId = parameters[0];
        int level = int.Parse(parameters[1]);
        currentRequestId = requestId;
        currentLevel = level;
        isRequestingNewGame = false;

        if (Player.Instance != null)
        {
            Player.Instance.PlayerID = currentRequestId;
        }

        if (!string.IsNullOrEmpty(CurrentSaveData))
        {
            try
            {
                var saveData = JsonUtility.FromJson<PlayerData>(CurrentSaveData);
                saveData.PlayerID = currentRequestId;
                saveData.CurrentLevel = currentLevel;
                CurrentSaveData = JsonUtility.ToJson(saveData);
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Error updating save data with new request ID: {e}");
            }
        }
        
    }
    public void RequestNewGame(int level = 0)
    {
        if (isRequestingNewGame) return;

        isRequestingNewGame = true;

#if UNITY_WEBGL && !UNITY_EDITOR
        RequestNewGameFromJS(level);
#endif
        CurrentSaveData = string.Empty;
        SaveManager.DeleteSave();
    }

    public void EndGame()
    {
        if (string.IsNullOrEmpty(currentRequestId))
        {
            Debug.LogError("Attempting to end game without RequestID!");
            return;
        }

        var data = JsonUtility.FromJson<PlayerData>(CurrentSaveData);
        // Ensure all required fields are set
        data.PlayerID = currentRequestId;
        data.CurrentLevel = Player.Instance.CurrentLevel;
        data.Star = Player.Instance.Star;
        data.Score = Player.Instance.Score;

        // Convert back to JSON with all required fields
        string updatedGameData = JsonUtility.ToJson(data);
        // Debug.Log($"Sending end game data: {updatedGameData}");

#if UNITY_WEBGL && !UNITY_EDITOR
        EndGameFromJS(updatedGameData);
#endif
    }

    public void UpdatePlayerWithStoredId()
    {
        if (Player.Instance != null && !string.IsNullOrEmpty(currentRequestId))
        {
            //  Debug.Log($"Updating Player with stored RequestID: {currentRequestId}");
            Player.Instance.PlayerID = currentRequestId;
            Player.Instance.CurrentLevel = currentLevel;
        }
    }

    public string GetCurrentRequestId() => currentRequestId;

    public void SetCurrentSaveData(string newData)
    {       
        CurrentSaveData = newData;
        SaveManager.Load(CurrentSaveData);
    }
}