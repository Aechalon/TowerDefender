using UnityEngine;
using UnityEngine.UI;


public class UIToggle : MonoBehaviour
{
    [SerializeField] private UIContent.Content _content;

    public bool Interactable {  get; private set; }
    public bool IsOn {  get; private set; }
    public Toggle ToggleComponent { get; private set; }
    
    public void ToggleInteractable()
    {
        Interactable = !Interactable;
        ToggleComponent.interactable = Interactable;
    }
    public void ToggleIsOn()
    {
        IsOn = !IsOn;
        ToggleComponent.isOn = IsOn;
    }

    private void Awake()
    {
        ToggleComponent = GetComponent<Toggle>();
    }

  
}
