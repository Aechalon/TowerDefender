using UnityEngine;
using UnityEngine.UI;

public class LevelItem : MonoBehaviour
{
    public bool Focus { get; private set; }
    public Level Level { get; private set; }
    public StageItem StageItem { get; private set; }
    public PathItem PathItem { get; private set; }
    public Button Button;
    public GameObject LockIcon { get; private set; }
    public void Awake()
    {
        StageItem = GetComponentInChildren<StageItem>();
        PathItem = GetComponentInChildren<PathItem>();
        Button = GetComponentInChildren<Button>();
        LockIcon = transform.GetChild(transform.childCount - 1).gameObject;
    }
    public void SetLevel(Level level)
    {
        Level = level;

        Button.onClick.AddListener(OnClick);
    }
    public void OnClick()
    {
        LevelManager.Instance.CurrentLevel = Level;
        GameClientSDK.Instance.StartGame(Level.LevelIndex);
        LevelManagerUI.Instance.SetBackground(Level.LevelName);
        LevelManagerUI.Instance.Event.AnimationComponent.Play();
    }
  
    public void CheckReward(Level level)
    {
        StageItem.CheckReward(level);
        PathItem.CheckReward(level);
    }
    public void SetStarLevel(int grade)
    {
        StageItem.SetStarLevel(grade);
        Level.Star = grade;
    }
    public void SetPath(Level.Path path, bool state )
    {
        PathItem.SetPath(path, state);
    }
    public void SetFocus(int level, bool current)
    {
        bool unlocked = current || Level.Star > 0; 
        Focus = current;
        Button.interactable = unlocked;
        LockIcon.SetActive(!unlocked);

        StageItem.SetFocus(level, current);
    }

}
