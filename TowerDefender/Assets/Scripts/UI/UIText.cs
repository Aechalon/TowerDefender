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
        RefreshText();  
    }
    public void RefreshText() => TextComponent.text = GetText();
    public UIContent.Content GetContent() => _content;

    public string GetText()
    {
        switch (_content)
        {
            case UIContent.Content.Gold:         
                return Player.Instance.PlayerGold.Gold.ToString("00");
            case UIContent.Content.Wave:
                return Player.Instance.CurrentWave.ToString();
            case UIContent.Content.PlayerMana:
                return Player.Instance.PlayerMana.Mana.ToString();
            case UIContent.Content.SpellA:
                return MistSpell.Attribute.Cost.ToString();
            case UIContent.Content.SpellB:
                return SinkHoleSpell.Attribute.Cost.ToString();
            case UIContent.Content.SpellC:
                return LightningSpell.Attribute.Cost.ToString();
            default:
                return null;
        }
    }
    public void ModifyText(int newText) => TextComponent.text = newText.ToString();

}
