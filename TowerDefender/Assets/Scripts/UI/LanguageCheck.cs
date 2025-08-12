using Lean.Localization;
using UnityEngine;
using UnityEngine.UI;

public class LanguageCheck : MonoBehaviour
{
    [SerializeField] private Button SwitchButton;

    private void Awake()
    {
        SwitchButton.gameObject.SetActive(LeanLocalization.GetFirstCurrentLanguage() == "Chinese");
            
    }
}
