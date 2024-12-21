using TMPro;
using UnityEngine;

public class GameStatePanel : MonoBehaviour
{
    public TextMeshProUGUI TextToDisplay;
    public Animation Anim {  get; private set; }

    public static GameStatePanel Instance { get; private set; }

    public void Awake()
    {
        Instance = this;        
        TextToDisplay = GetComponentInChildren<TextMeshProUGUI>();
        Anim = GetComponent<Animation>();
        
    }
    public void DisplayMessage(string message)
    {
        TextToDisplay.text = message;
        Anim.Play();
    }
}
