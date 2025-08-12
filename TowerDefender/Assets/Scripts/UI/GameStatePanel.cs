using Lean.Localization;
using UnityEngine;
using UnityEngine.UI;

public class GameStatePanel : MonoBehaviour
{
    public Text TextToDisplay;
    public LeanLocalizedText LeanLocalizedText { get; private set; }
    public static GameStatePanel Instance { get; private set; }
    public ToggleAnimation ToggleAnimation { get; private set; }

    public void Awake()
    {
        Instance = this;        
        TextToDisplay = GetComponentInChildren<Text>();
        LeanLocalizedText = GetComponentInChildren<LeanLocalizedText>();
        ToggleAnimation = GetComponent<ToggleAnimation>();
    }
    public void DisplayMessage(string message)
    {
        LeanLocalizedText.TranslationName = message;
        //  TextToDisplay.text = LeanLocalization.GetTranslationText(message);
        ToggleAnimation.ToggleState(true);
    }
}
