using TMPro;
using UnityEngine;       
using UnityEngine.UI;

public class UnitHandlerElement : MonoBehaviour
{
    [SerializeField] private ElementType elementType;
    [SerializeField] private Content elementContent;
    public Transform PanelTransform { get; private set; }
    public TextMeshProUGUI TextComponent {  get; private set; }
    public Toggle ToggleComponent { get; private set; }
    public Button ButtonComponent { get; private set; }

    private void Awake()
    {
        switch (elementType)
        {
            case ElementType.Text:
                TextComponent = GetComponent<TextMeshProUGUI>();
                break;
            case ElementType.Button:
                ButtonComponent = GetComponent<Button>();
                break;
            case ElementType.Toggle:
                ToggleComponent = GetComponent<Toggle>();
                break;
            case ElementType.Panel:
                PanelTransform = transform;
                break;
        }
    }

    public ElementType GetElementType() => elementType;
    public Content GetElementContent() => elementContent;

    public enum ElementType
    {
        Text,
        Toggle,
        Button,
        Panel,
        Image,
    }
    public enum Content
    {
        HP,
        MaxHP,
        Gold,
        AddUnitA,
        AddUnitB,
        RemoveUnitA,
        RemoveUnitB,
        HeroA,
        HeroB,
        HeroC,
        Cost,
        Purchase,
        PlayerReady,
        Cancel,
        None,
    }
    
}
