using TMPro;
using UnityEngine;

public class UIPanelText : MonoBehaviour
{
    [SerializeField] private GamePanelType _gamePanelType;
    private enum GamePanelType
    {
        Gold,
        Wave
    }
    public TextMeshProUGUI TextLabel { get; private set; }

    private void Start()
    {
        TextLabel = GetComponentInChildren<TextMeshProUGUI>();
        GetPlayerStats();
        
    }
    private void GetPlayerStats()
    {
        switch (_gamePanelType)
        {
            case GamePanelType.Gold:
                TextLabel.text = Player.Instance.OwnedGold.ToString("00");
                break;
            case GamePanelType.Wave:
                TextLabel.text = Player.Instance.CurrentWave.ToString();
                break;
        }
    }
    private void ModifyAmount(int newText) => TextLabel.text = newText.ToString();

}
