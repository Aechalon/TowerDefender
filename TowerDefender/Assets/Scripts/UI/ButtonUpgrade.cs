using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ButtonUpgrade : MonoBehaviour
{
    [SerializeField] private UnitLevelType _unitLevelType;
    [SerializeField] private TextMeshProUGUI _textCost;
    [SerializeField] private TextMeshProUGUI _textLevel;
    private Button _buttonUpgrade;
    private void Start()
    {
        _buttonUpgrade = GetComponentInChildren<Button>();
        LoadPlayerData();
    }
    private void LoadPlayerData()
    {
        _textCost.text = "+" + Player.Instance.GetUpgradeCost(_unitLevelType).ToString() + " Gold";
        _textLevel.text = Player.Instance.GetUnitLevel(_unitLevelType).ToString();
        _buttonUpgrade.gameObject.GetComponent<Image>().color = LevelColorManager
            .Instance.GetLevelColor(Player.Instance.UnitLevel[(int)_unitLevelType]);
        Debug.Log(LevelColorManager
            .Instance.GetLevelColor(Player.Instance.UnitLevel[(int)_unitLevelType]));
        
    }
}
