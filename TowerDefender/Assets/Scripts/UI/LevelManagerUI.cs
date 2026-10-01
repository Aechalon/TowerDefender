using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelManagerUI : MonoBehaviour
{
    public static LevelManagerUI Instance;
    public Transform Content { get; private set; }
    public Image BGImage;
    public AnimationEvent Event;
    // Shown while level items are loading (first web visit has to download the Addressables bundle)
    public GameObject LoadingScreen;

    public void Awake()
    {
        Instance = this;
        Content = transform.GetChild(0);
    }
    private async void Start()
    {
        SetLoading(true);
        // Awaited inside try/catch so exceptions are logged instead of silently dropped
        try
        {
            await InitializeLevel();
        }
        catch (System.Exception e)
        {
            Debug.LogException(e);
        }
        finally
        {
            SetLoading(false);
        }
    }
    public void SetLoading(bool state)
    {
        if (LoadingScreen != null)
            LoadingScreen.SetActive(state);
    }
    public async Task SetBackground(string levelName)
    {
        if (BGImage == null) return;
        BGImage.sprite = await AssetLoader.Instance.Load<Sprite>(GetBackgroundImage(levelName));

    }
    private string GetBackgroundImage(string levelName)
    {
        return levelName switch
        {
            "HomelandInvasion" => GameResourcePath.MapName_HomelandInvasion,
            _ => GameResourcePath.MapName_HomelandInvasion,
        };
    }
    public async Task InitializeLevel()
    {
        var levelManager = LevelManager.Instance;
        if (levelManager == null)
        {
            Debug.LogWarning("LevelManager not found, cannot initialize levels");
            return;
        }
        var levelList = levelManager.GetLevelList();
        if (levelList == null || levelList.Length == 0) return;

        var levelData = levelManager.WorldData;
        // No game data from GameClientSDK: start fresh with only the first level unlocked
        bool hasGameData = HasGameData(levelData);
        if (!hasGameData)
            Debug.Log("No game data available, starting with first level unlocked");

        for (int i = 0; i < levelList.Length; i++)
        {
            GameObject levelItem = await AssetLoader.Instance.Spawn(GameResourcePath.StagePPath, null, null, Content);

            var levelAttribute = levelItem.GetComponent<LevelItem>();
            levelAttribute.SetLevel(levelList[i]);
            // Safe access to level data, using i to match the array index.
            // Without game data every level resets to 0 stars so stale Level.Star values can't unlock levels
            if (hasGameData && i < levelData.Length &&
                levelData[i]?.WorldData != null && levelData[i].WorldData.Length > 0)
                levelAttribute.SetStarLevel(levelData[i].WorldData[0].Grade);
            else
                levelAttribute.SetStarLevel(0);
         
            levelAttribute.CheckReward(levelList[i]);
            levelAttribute.SetPath(levelList[i].LevelPath, true);         
            levelAttribute.SetFocus(i + 1, false);

            if (levelList[i].LevelIndex > 1)
                levelAttribute.SetPath(Level.Path.Left, true);
            if (levelList[i].LevelIndex == levelList.Length-1)
                levelAttribute.SetPath(Level.Path.Right, false);
        }
    
        // Set focus on first incomplete level (the first level when there is no game data)
        int itemCount = Mathf.Min(Content.childCount, levelList.Length);
        for (int i = 0; i < itemCount; i++)
        {
            var level = levelList[i];
            var levelAttribute = Content.GetChild(i).GetComponent<LevelItem>();
            if (level.Star <= 0)
            {
                levelAttribute.SetFocus(i + 1, true);
                break;
            }
        }
    }
    private bool HasGameData(World[] levelData)
    {
        if (levelData == null) return false;
        foreach (var world in levelData)
            if (world?.WorldData != null && world.WorldData.Length > 0)
                return true;
        return false;
    }
    public void TransitionTo(int i) => SceneManager.LoadScene(i);
}

