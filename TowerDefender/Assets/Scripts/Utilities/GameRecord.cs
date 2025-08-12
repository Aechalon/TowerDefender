using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameRecord : MonoBehaviour
{
    public Image MapImage { get; private set; }
    public TextMeshProUGUI MapText { get; private set; }
    public TextMeshProUGUI LevelText { get; private set; }
    public TextMeshProUGUI ScoreText { get; private set; }
    public Image[] Star { get; private set; }

    public void Awake()
    {
        Transform[] Content = new Transform[transform.childCount];
        for (int i = 0; i < transform.childCount; i++)
            Content[i] = transform.GetChild(i);
        MapImage = Content[0].GetComponent<Image>();
        MapText = Content[1].GetComponent<TextMeshProUGUI>();
        LevelText = Content[2].GetComponent<TextMeshProUGUI>();
        ScoreText = Content[3].GetComponent<TextMeshProUGUI>();
        Star = transform.GetChild(transform.childCount - 1).GetComponentsInChildren<Image>();

    }
    public void SetRecord(World worldData)
    {
        MapImage.sprite =
        Resources.Load<Sprite>(MapIcon(worldData.WorldData[0].Map));
        MapText.text = MapName(worldData.WorldData[0].Map);
        LevelText.text = $"LVL {worldData.WorldData[0].Level}";
        ScoreText.text = worldData.WorldData[0].Score.ToString();
        if (worldData.WorldData[0].Grade < 1) return;
        for (int i = 0; i < worldData.WorldData[0].Grade -1; i++)
            Star[i].sprite = Resources.Load<Sprite>(StarIcon(true));
    }
    public string MapIcon(int mapIndex)
    {
        return mapIndex switch
        {
            0 => GameResourcePath.MapIcon_HomelandInvasion,
            1 => GameResourcePath.MapIcon_DarkenKingdom,
            2 => GameResourcePath.MapIcon_SkullKingdom,
            _ => GameResourcePath.MapIcon_HomelandInvasion,
        };
    }
    public string StarIcon(bool state)
    {
        return state ? GameResourcePath.StarPath : GameResourcePath.StarEmptyPath;
    }

    public string MapName(int mapIndex)
    {
        return mapIndex switch
        {
            0 => "Homeland Invasion",
            1 => "Darken Kingdom",
            2 => "Skull Kingdom",
            _ => "Homeland Invasion",
        };
    }
}
