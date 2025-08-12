using TMPro;
using UnityEngine;       
using UnityEngine.UI;

public class UnitHandlerElement : MonoBehaviour
{
    [SerializeField] private ElementType elementType;
    [SerializeField] private Content elementContent;
    public Transform PanelTransform { get; private set; }
    public Text TextLegacyComponent {  get; private set; }
    public TextMeshProUGUI TextComponent {  get; private set; }
    public Toggle ToggleComponent { get; private set; }
    public Button ButtonComponent { get; private set; }

    private void Awake()
    {
        switch (elementType)
        {
            case ElementType.TextLegacy:
                TextLegacyComponent = GetComponent<Text>();
                break;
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
        TextLegacy,
    }
    public enum Content
    {
        ElementA = 0,
        ElementB = 1,
        ReduceElementB = 2,
        ElementC = 3,
        AddElementD = 4,
        AddElementE = 5,
        RemoveElementD = 6,
        RemoveElementE = 7,
        ElementF = 8,
        ElementG = 9,
        ElementH = 10,
        ElementSubF = 11,
        ElementSubG = 12,
        ElementSubH = 13,
        ElementI = 14,
        ElementJ = 15,
        ElementK = 16,
        ElementL = 17,
        ElementM = 18,
        ElementN = 19,
        ElementO  = 20,
        ElementCostB = 21,
        ElementCostD = 22,
        ElementCostE = 23,
        ElementCostF = 24,
        ElementCostG = 25,
        ElementCostH = 26,
        ElementCostP = 27,
        AddElementP = 28,
        RemoveElementP = 29,
        None = 21,
    }
    
}
