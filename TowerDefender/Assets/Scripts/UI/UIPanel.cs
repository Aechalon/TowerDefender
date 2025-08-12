using UnityEngine;

public class UIPanel: MonoBehaviour
{
    [SerializeField] private UIContent.Content _content;

    public UIContent.Content GetContent() => _content;

}
