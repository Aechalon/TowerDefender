using Lean.Localization;
using UnityEngine;
using UnityEngine.UI;

public class LanguageModifier : MonoBehaviour
{
    public LeanLocalization leanLocal;
    public Toggle LocalToggle {  get; private set; }
    private void Awake()
    {
        LocalToggle = GetComponent<Toggle>();
        LocalToggle.isOn = leanLocal.CurrentLanguage == "Chinese";
    }
    public void ToggleLanguage(bool state) => leanLocal.SetCurrentLanguage(state ? "Chinese" : "English");
}
