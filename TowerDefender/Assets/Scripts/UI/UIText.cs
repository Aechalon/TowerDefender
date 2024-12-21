using TMPro;
using UnityEngine;

public class UIText : MonoBehaviour
{
    [SerializeField] private UIContent.Content _content;

    public TextMeshProUGUI TextComponent { get; private set; }

    private void Awake()
    {
        TextComponent = GetComponentInChildren<TextMeshProUGUI>();
    }
    private void Start()
    {
        SendTextComponent();
        RefreshText();  
    }
    public void RefreshText() => TextComponent.text = GetText();

    private void SendTextComponent()
    {
        switch (_content)
        {
            case UIContent.Content.Gold:
                Player.Instance.GoldText = this;
                break;
            case UIContent.Content.Wave:
                Player.Instance.WaveText = this;
                break;

        }
    }

    public string GetText()
    {
        switch (_content)
        {
            case UIContent.Content.Gold:         
                return Player.Instance.OwnedGold.ToString("00");
            case UIContent.Content.Wave:
                return Player.Instance.CurrentWave.ToString();
            default:
                return null;
        }
    }
    private void ModifyText(int newText) => TextComponent.text = newText.ToString();

}
