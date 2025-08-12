using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UIButton : MonoBehaviour
{
    [SerializeField] private UIContent.Content _content;

    public Button ButtonComponent { get; private set; }

    private void Awake()
    {
        ButtonComponent = GetComponent<Button>();
    }
    private void Start()
    {
        ButtonComponent.onClick.AddListener(GetAction());
    }
    public UIContent.Content GetContent() => _content;

    public UnityAction GetAction()
    {
        switch (_content)
        {
            case UIContent.Content.Wave:
                return () => LevelSpawner.Instance.PlayerReady();
            case UIContent.Content.Speed:
                return () => GameSceneManager.Instance.ToggleGameSpeed();
            case UIContent.Content.Pause:
                return () => GameSceneManager.Instance.OpenGameSettings();
            case UIContent.Content.Gold:
                return null;
            case UIContent.Content.SpellA:
                return () => PlayerSpellManager.Instance.UseSpell(BaseSpell.Type.Mist);
            case UIContent.Content.SpellB:
                return () => PlayerSpellManager.Instance.UseSpell(BaseSpell.Type.SinkHole);
            case UIContent.Content.SpellC:
                return () => PlayerSpellManager.Instance.UseSpell(BaseSpell.Type.Lightning);
            default:
                return null;
        }
    }
}
