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
        Text = FindSceneElements<UIText>();
        Button = FindSceneElements<UIButton>();
        Panel = FindSceneElements<UIPanel>();
        Slider = FindSceneElements<UISlider>();
    }

    // Resources.FindObjectsOfTypeAll also returns prefab assets and, on a retry, the previous
    // scene's UI that is still being unloaded. Those never ran Awake (or are about to be destroyed),
    // so lookups landing on them return elements with null ButtonComponent/Slider.
    // Only take elements in this handler's scene, which is the one being loaded.
    private T[] FindSceneElements<T>() where T : Component
    {
        T[] all = Resources.FindObjectsOfTypeAll<T>();
        var found = new System.Collections.Generic.List<T>(all.Length);
        foreach (T element in all)
            if (element != null && element.gameObject.scene == gameObject.scene)
                found.Add(element);
        return found.ToArray();
    }

    public UIButton GetButton(UIContent.Content content)
    {
        foreach(UIButton button in Button)
            if(button != null && content == button.GetContent())
                return button;
        return null;
    }
    public UIText GetText(UIContent.Content content)
    {
        foreach (UIText text in Text)
            if (text != null && content == text.GetContent())
                return text;
        return null;
    }
    public UIPanel GetPanel(UIContent.Content content)
    {
        foreach (UIPanel panel in Panel)
            if (panel != null && content == panel.GetContent())
                return panel;
        return null;
    }
    public UISlider GetSlider(UIContent.Content content)
    {
        foreach (UISlider slider in Slider)
            if (slider != null && content == slider.GetContent())
                return slider;
        return null;
    }
}
