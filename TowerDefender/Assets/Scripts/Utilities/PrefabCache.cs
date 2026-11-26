using UnityEngine;
using System.Collections.Generic;
using System.Threading.Tasks;

// Loads one inactive template per Addressables path so callers can create
// copies synchronously instead of awaiting an InstantiateAsync each time.
// Lives in the active scene and is torn down with it.
public class PrefabCache : MonoBehaviour
{
    private static PrefabCache _instance;
    public static PrefabCache Instance
    {
        get
        {
            if (_instance == null)
                _instance = new GameObject(nameof(PrefabCache)).AddComponent<PrefabCache>();
            return _instance;
        }
    }

    private readonly Dictionary<string, Task<GameObject>> _templates = new Dictionary<string, Task<GameObject>>();

    public Task Preload(string path)
    {
        if (!_templates.TryGetValue(path, out Task<GameObject> load))
        {
            load = LoadTemplate(path);
            _templates[path] = load;
        }
        return load;
    }

    // Returns an active copy, or null while the template is still loading
    public GameObject Create(string path, Vector3 position, Quaternion rotation, Transform parent)
    {
        if (!_templates.TryGetValue(path, out Task<GameObject> load)
            || load.Status != TaskStatus.RanToCompletion
            || load.Result == null)
            return null;

        GameObject copy = Instantiate(load.Result, position, rotation, parent);
        copy.SetActive(true);
        return copy;
    }

    private async Task<GameObject> LoadTemplate(string path)
    {
        GameObject template = await AssetLoader.Instance.Spawn(path, parent: transform);
        if (template != null)
            template.SetActive(false);
        return template;
    }
}
