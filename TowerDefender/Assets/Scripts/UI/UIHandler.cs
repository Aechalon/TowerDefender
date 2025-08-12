using UnityEngine;

public class UIHandler : MonoBehaviour
{
    public static UIHandler Instance { get; private set; }
    public UIButton[] Button {  get; private set; }
    public UIText[] Text {  get; private set; }
    public UIPanel[] Panel {  get; private set; }
    public UISlider[] Slider { get; private set; }

    private void Awake()
    {
        Instance = this;
        GetAllUIElement();
    }

    private void GetAllUIElement()
    {
        Text = Resources.FindObjectsOfTypeAll<UIText>();
        Button = Resources.FindObjectsOfTypeAll<UIButton>();
        Panel = Resources.FindObjectsOfTypeAll<UIPanel>();
        Slider = Resources.FindObjectsOfTypeAll<UISlider>();
    }

    public UIButton GetButton(UIContent.Content content)
    {
        foreach(UIButton button in Button)
            if(content == button.GetContent())
                return button;
        return null;
    }
    public UIText GetText(UIContent.Content content)
    {
        foreach (UIText text in Text)
            if (content == text.GetContent())
                return text;
        return null;
    }
    public UIPanel GetPanel(UIContent.Content content)
    {
        foreach (UIPanel panel in Panel)
            if (content == panel.GetContent())
                return panel;
        return null;
    }
    public UISlider GetSlider(UIContent.Content content)
    {
        foreach (UISlider slider in Slider)
            if (content == slider.GetContent())
                return slider;
        return null;
    }
}
