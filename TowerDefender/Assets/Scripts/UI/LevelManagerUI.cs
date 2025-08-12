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

    public void Awake()
    {
        Instance = this;
        Content = transform.GetChild(0);
    }
    private void Start()
    {
        _ = InitializeLevel();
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
        var levelList = levelManager.GetLevelList();
        var levelData = levelManager.WorldData;
        for (int i = 0; i < levelList.Length; i++)
        {
            GameObject levelItem = await AssetLoader.Instance.Spawn(GameResourcePath.StagePPath, null, null, Content);

            var levelAttribute = levelItem.GetComponent<LevelItem>();
            levelAttribute.SetLevel(levelList[i]);
            // Safe access to level data, using i to match the array index
            if (levelData != null && i < levelData.Length &&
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
    
        // Set focus on first incomplete level
        for (int i = 0; i < Content.childCount; i++)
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
    public void TransitionTo(int i) => SceneManager.LoadScene(i);
}

