using UnityEngine;
using UnityEngine.UI;

public class UISlider : MonoBehaviour
{
    [SerializeField] private UIContent.Content _content;

    public Slider Slider { get; private set; }

    private void Awake()
    {
        Slider = GetComponent<Slider>();
    }
    public UIContent.Content GetContent() => _content;
}
