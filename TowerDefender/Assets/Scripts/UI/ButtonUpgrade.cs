using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ButtonUpgrade : MonoBehaviour
{
    [SerializeField] private UnitLevelType _unitLevelType;
    [SerializeField] private TextMeshProUGUI _textCost;
    [SerializeField] private TextMeshProUGUI _textLevel;
    private Button _buttonUpgrade;
    private int _cost;
    private int _level;
    private void Start()
    {
        _buttonUpgrade = GetComponentInChildren<Button>();
        _buttonUpgrade.onClick.AddListener(()=> UpgradeUnit()); 
        LoadCost();
    }
    private void LoadCost()
    {
        _cost = Player.Instance.GetUpgradeCost(_unitLevelType);
        _level = Player.Instance.GetUnitLevel(_unitLevelType);
        _textCost.text = "+" + _cost.ToString() + " Gold";
        _textLevel.text = _level.ToString();
     
        _buttonUpgrade.gameObject.GetComponent<Image>().color = LevelColorManager
            .Instance.GetLevelColor(Player.Instance.UnitLevel[(int)_unitLevelType]); 
        
    }
    private void UpgradeUnit()
    {
        if (Player.Instance.OwnedGold < _cost) return;
        Player.Instance.OwnedGold -= _cost;
        Player.Instance.GoldText.RefreshText();
        Player.Instance.UnitLevel[(int)_unitLevelType] += 1;
        LoadCost();
        Player.Instance.SaveData();
    }

}
