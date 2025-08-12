using TMPro;
using UnityEngine;

public class StageItem : MonoBehaviour
{
    public Transform[] StagePanel { get; private set; }
    public TextMeshProUGUI TextLevel;
    public Transform[] Star;
    public Transform Focus { get; private set; }
    public void Awake()
    {
        StagePanel = new Transform[transform.childCount];
        TextLevel = GetComponentInChildren<TextMeshProUGUI>();    

        for (int i = 0; i < transform.childCount; i++)
            StagePanel[i] = transform.GetChild(i);

        Transform parentAtt = StagePanel[0];
        Transform parentStar = parentAtt.transform.GetChild(parentAtt.childCount-1);

        int childCount = parentStar.childCount;
        Star = new Transform[childCount];

        for (int i = 0; i < childCount; i++)
            Star[i] = parentStar.GetChild(i);
        
    }
    public void SetFocus(int level, bool current)
    {
        TextLevel.text = level.ToString();
        StagePanel[0].GetChild(1).transform.gameObject.SetActive(current);
        if (!current) return;
        TextLevel.alignment = TextAlignmentOptions.Midline;
    }
    public void SetStarLevel(int star)
    {
        if(star <= 0) return;
        for(int i = 0; i < star; i++)
            Star[i].gameObject.SetActive(true);
    }
    public void CheckReward(Level level)
    {
        int i = 0;
        i += level.HasGold ? 1 : 0;
        i += level.HasMats ? 1 : 0;
        if(i <= 0) return;  
        for(int j = 0; j < i-1; i++)
            StagePanel[j].gameObject.SetActive(true);   
    }


}

