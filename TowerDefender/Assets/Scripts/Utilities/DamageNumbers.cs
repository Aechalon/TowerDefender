using UnityEngine;
using TMPro;
using System.Threading.Tasks;

// One shared pool of floating damage numbers for every mob. Each mob used to load its own
// pool of 5 texts and turn it toward the camera every frame.
// Each text sits under its own anchor: the text's animation drives its local position,
// scale and fade, so the anchor decides where the number appears.
// Lives in the active scene and is torn down with it.
public class DamageNumbers : MonoBehaviour
{
    private static DamageNumbers _instance;
    public static DamageNumbers Instance
    {
        get
        {
            if (_instance == null)
                _instance = new GameObject(nameof(DamageNumbers)).AddComponent<DamageNumbers>();
            return _instance;
        }
    }

    // Enough for a full wave taking hits at once; when exceeded the oldest number is reused
    private const int PoolSize = 48;
    private const float TextSize = 8;

    private Transform[] _anchors;
    private TextMeshPro[] _texts;
    private int _next;
    private Task _load;
    private Camera _camera;

    public Task Preload() => _load ??= Load();

    private async Task Load()
    {
        GameObject template = await AssetLoader.Instance.Spawn(GameResourcePath.FloatingTextPPath, parent: transform);
        if (template == null || this == null) return;
        template.SetActive(false);

        var anchors = new Transform[PoolSize];
        var texts = new TextMeshPro[PoolSize];
        for (int i = 0; i < PoolSize; i++)
        {
            anchors[i] = new GameObject("DamageNumber").transform;
            anchors[i].SetParent(transform, false);
            TextMeshPro text = Instantiate(template, anchors[i]).GetComponent<TextMeshPro>();
            text.fontSize = TextSize;
            texts[i] = text;
        }
        _anchors = anchors;
        _texts = texts;
    }

    // worldPosition: where the number starts; scale: the mob's scale, which the old
    // per-mob pool inherited by being its child
    public void Show(Vector3 worldPosition, Vector3 scale, int damage, bool critical)
    {
        if (_texts == null)
        {
            Preload();
            return;
        }
        if (_camera == null) _camera = Camera.main;

        int i = _next;
        _next = (_next + 1) % PoolSize;

        Transform anchor = _anchors[i];
        anchor.SetPositionAndRotation(worldPosition,
            _camera != null ? _camera.transform.rotation : Quaternion.identity);
        anchor.localScale = scale;

        TextMeshPro text = _texts[i];
        text.color = critical ? Color.red : Color.white;
        text.SetText("-{0}", damage);
        // Re-enabling restarts the float-up animation, which disables the text when it ends
        text.gameObject.SetActive(false);
        text.gameObject.SetActive(true);
    }
}
