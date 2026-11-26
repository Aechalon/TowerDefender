using UnityEngine;
using System.Collections.Generic;
using System.Threading.Tasks;

// Keeps gate units (archers, cannons) and heroes alive once spawned: a unit that dies is
// hidden and handed to the next purchase, and each hero exists once and is moved between
// gates instead of being destroyed and re-instantiated.
// Lives in the active scene and is torn down with it.
public class GateUnitPool : MonoBehaviour
{
    private static GateUnitPool _instance;
    public static GateUnitPool Instance
    {
        get
        {
            if (_instance == null)
                _instance = new GameObject(nameof(GateUnitPool)).AddComponent<GateUnitPool>();
            return _instance;
        }
    }

    private readonly Dictionary<string, Stack<BaseGateUnit>> _available = new Dictionary<string, Stack<BaseGateUnit>>();
    private readonly Dictionary<Hero.GateHero, Task<HeroUnit>> _heroes = new Dictionary<Hero.GateHero, Task<HeroUnit>>();

    // Reuses a hidden unit from the same prefab, or spawns one. Same placement as AssetLoader.Spawn.
    public async Task<T> Get<T>(string path, Vector3 position, Quaternion rotation, Transform parent = null) where T : BaseGateUnit
    {
        Stack<BaseGateUnit> stack = GetStack(path);
        while (stack.Count > 0)
        {
            BaseGateUnit unit = stack.Pop();
            if (unit == null) continue;

            Transform unitTransform = unit.transform;
            unitTransform.SetParent(parent, false);
            unitTransform.SetPositionAndRotation(position, rotation);
            unitTransform.localScale = unit.SpawnScale;
            unit.gameObject.SetActive(true);
            unit.ResetUnit();
            return unit as T;
        }

        GameObject spawned = await AssetLoader.Instance.Spawn(path, position, rotation, parent);
        if (spawned == null) return null;

        BaseGateUnit created = spawned.GetComponent<BaseGateUnit>();
        created.Pooled = true;
        created.PoolKey = path;
        created.SpawnScale = spawned.transform.localScale;
        return created as T;
    }

    // The single instance of this hero, wherever it currently is (another gate, or hidden)
    public Task<HeroUnit> GetHero(Hero.GateHero type, Vector3 spawnPosition)
    {
        if (!_heroes.TryGetValue(type, out Task<HeroUnit> load)
            || (load.IsCompleted && (load.Status != TaskStatus.RanToCompletion || load.Result == null)))
        {
            load = SpawnHero(type, spawnPosition);
            _heroes[type] = load;
        }
        return load;
    }

    private async Task<HeroUnit> SpawnHero(Hero.GateHero type, Vector3 spawnPosition)
    {
        GameObject hero = await AssetLoader.Instance.Spawn(
            GameResourcePath.HeroPPath + type + ".prefab", spawnPosition, Quaternion.identity);
        if (hero == null) return null;

        HeroUnit unit = hero.GetComponent<HeroUnit>();
        unit.Pooled = true;
        unit.SpawnScale = hero.transform.localScale;
        return unit;
    }

    // Hides the unit until it is needed again
    public void Return(BaseGateUnit unit)
    {
        if (unit == null || unit.InPool) return;
        unit.InPool = true;
        unit.gameObject.SetActive(false);
        unit.transform.SetParent(transform, false);

        // Heroes stay reachable through _heroes; only regular units queue up for reuse
        if (unit.PoolKey != null)
            GetStack(unit.PoolKey).Push(unit);
    }

    private Stack<BaseGateUnit> GetStack(string path)
    {
        if (!_available.TryGetValue(path, out Stack<BaseGateUnit> stack))
        {
            stack = new Stack<BaseGateUnit>();
            _available[path] = stack;
        }
        return stack;
    }
}
