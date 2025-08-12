using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ButtonUpgrade : MonoBehaviour
{
    [SerializeField] private GateUnit.UnitUpgradeType _gateUpgradeType;
    [SerializeField] private TextMeshProUGUI _textCost;
    [SerializeField] private TextMeshProUGUI _textLevel;
    private Button _buttonUpgrade;
    private int _cost;
    private int _level;
    private void Start()
    {
        _buttonUpgrade = GetComponent<Button>();
        _buttonUpgrade.onClick.AddListener(()=> UpgradeUnit()); 
        _ = LoadCost();
    }
    private async Task LoadCost()
    {
        _cost = GateUnit.GetUnitUpgradeCost(_gateUpgradeType);
        _level = GateUnit.GetUnitLevel(_gateUpgradeType);
        _textCost.text = _cost.ToString();

        _textLevel.text = _level.ToString();

        _buttonUpgrade.gameObject.GetComponent<Image>().sprite = await
            AssetLoader.Instance.Load<Sprite>(LevelColorManager
            .Instance.GetUnitLevelColor((int)_gateUpgradeType, Player.Instance.UnitLevel[(int)_gateUpgradeType]));
        
    }
    private void UpgradeUnit()
    {
        if (Player.Instance.PlayerGold.Gold < _cost) return;
        GateUnit.UpgradeUnit(_gateUpgradeType);
        _ = LoadCost();
    }

}
