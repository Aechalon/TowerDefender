using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameRecordManager : MonoBehaviour
{
    public Transform Content {  get; private set; }
    public Transform TextEmpty { get; private set; }
    private void Awake()
    {
        Content = transform.GetComponentInChildren<ScrollRect>().content;
        TextEmpty = transform.GetChild(1);
    }
    private void OnEnable()    
    {
        ShowRecord();
    }
    public void ShowRecord()
    {
        foreach(Transform child in Content)
            Destroy(child.gameObject);
        if (LevelManager.Instance.WorldData[0] == null) return;

        TextEmpty.gameObject.SetActive(false);
        foreach (var record in LevelManager.Instance.WorldData)
            if (record.WorldData[0].Score > 0)
            SetRecord(record);
    }
    public void SetRecord(World worldData)
    {
        GameObject record = Instantiate(
            Resources.Load<GameObject>(GameResourcePath.HistoryItemPPath), Content);
        var recordAttribute = record.GetComponent<GameRecord>();
        recordAttribute.SetRecord(worldData);
    }
}
