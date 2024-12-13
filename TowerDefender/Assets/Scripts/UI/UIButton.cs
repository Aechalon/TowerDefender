using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UIButton : MonoBehaviour
{
    [SerializeField] private UIContent.Content _content;

    public Button ButtonComponent { get; private set; }

    private void Start()
    {
        ButtonComponent = GetComponent<Button>();
        SendButtonComponent();
        ButtonComponent.onClick.AddListener(GetAction());
    }
    private void SendButtonComponent()
    {
        switch (_content)
        {
            case UIContent.Content.Wave:
                Player.Instance.WaveButton = this;
            break;
        }
    }
    public UnityAction GetAction()
    {
        switch (_content)
        {
            case UIContent.Content.Wave:
                return () => Player.Instance.StartWave();
            case UIContent.Content.Gold:
                return null;
            default:
                return null;
        }
    }
}
