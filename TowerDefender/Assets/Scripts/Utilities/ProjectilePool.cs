using UnityEngine;
using System.Collections.Generic;
using System.Threading.Tasks;

// Shared pool for basic attack projectiles, keyed by Addressables path.
// Lives in the active scene and is torn down with it.
public class ProjectilePool : MonoBehaviour
{
    private static ProjectilePool _instance;
    public static ProjectilePool Instance
    {
        get
        {
            if (_instance == null)
                _instance = new GameObject(nameof(ProjectilePool)).AddComponent<ProjectilePool>();
            return _instance;
        }
    }

    private readonly Dictionary<string, Task<Projectile>> _templates = new Dictionary<string, Task<Projectile>>();
    private readonly Dictionary<string, Stack<Projectile>> _available = new Dictionary<string, Stack<Projectile>>();

    // Loads the template once per path and adds `count` ready instances
    public async Task Preload(string path, int count = 1)
    {
        Projectile template = await GetTemplate(path);
        if (template == null || this == null) return;

        Stack<Projectile> stack = GetStack(path);
        for (int i = 0; i < count; i++)
            stack.Push(CreateInstance(path, template));
    }

    // Returns an inactive projectile, or null while its template is still loading
    public T Get<T>(string path) where T : Projectile
    {
        if (!_templates.TryGetValue(path, out Task<Projectile> load)
            || load.Status != TaskStatus.RanToCompletion
            || load.Result == null)
            return null;

        Stack<Projectile> stack = GetStack(path);
        Projectile projectile = stack.Count > 0 ? stack.Pop() : CreateInstance(path, load.Result);
        projectile.InPool = false;
        return projectile as T;
    }

    public static void Return(Projectile projectile)
    {
        if (_instance == null || projectile.InPool) return;
        projectile.InPool = true;
        _instance.GetStack(projectile.PoolKey).Push(projectile);
    }

    private Task<Projectile> GetTemplate(string path)
    {
        if (!_templates.TryGetValue(path, out Task<Projectile> load))
        {
            load = LoadTemplate(path);
            _templates[path] = load;
        }
        return load;
    }

    private async Task<Projectile> LoadTemplate(string path)
    {
        GameObject templateObj = await AssetLoader.Instance.Spawn(path, parent: transform);
        if (templateObj == null) return null;
        templateObj.SetActive(false);
        return templateObj.GetComponent<Projectile>();
    }

    private Projectile CreateInstance(string path, Projectile template)
    {
        Projectile projectile = Instantiate(template, transform);
        projectile.PoolKey = path;
        projectile.InPool = true;
        return projectile;
    }

    private Stack<Projectile> GetStack(string path)
    {
        if (!_available.TryGetValue(path, out Stack<Projectile> stack))
        {
            stack = new Stack<Projectile>();
            _available[path] = stack;
        }
        return stack;
    }
}
