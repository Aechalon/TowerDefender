using UnityEngine;
using System.Collections.Generic;
using System.Threading.Tasks;

public class MobPool : MonoBehaviour
{
    public static MobPool Instance;
    private Dictionary<Mob.MobType, Queue<Mob>> _mobPools;
    private Dictionary<Mob.MobType, Mob> _mobPrefabs;
    private Dictionary<Mob.MobType, int> _activeCount;
    private Dictionary<Mob.MobType, int> _peakActiveCount;
    private Dictionary<Mob.MobType, int> _totalCreated;
    private Transform _poolContainer;
    private const int MAX_INACTIVE_TIME = 30; // seconds
    private Dictionary<Mob, float> _inactiveTimers;

    private void Awake()
    {
        Instance = this;
        _mobPools = new Dictionary<Mob.MobType, Queue<Mob>>();
        _mobPrefabs = new Dictionary<Mob.MobType, Mob>();
        _activeCount = new Dictionary<Mob.MobType, int>();
        _peakActiveCount = new Dictionary<Mob.MobType, int>();
        _totalCreated = new Dictionary<Mob.MobType, int>();
        _inactiveTimers = new Dictionary<Mob, float>();
        _poolContainer = new GameObject("MobPool").transform;
        _poolContainer.parent = transform;
    }

    public void InitializePools(Mob[] mobPrefabs, int initialSize = 10)
    {
        foreach (Mob prefab in mobPrefabs)
        {
            Mob.MobType type = prefab.Stats.Type;
            _mobPrefabs[type] = prefab;
            _mobPools[type] = new Queue<Mob>();
            _activeCount[type] = 0;
            _peakActiveCount[type] = 0;
            _totalCreated[type] = 0;

            // Pre-instantiate mobs
            for (int i = 0; i < initialSize; i++)
            {
                _ = CreateNewMob(type);
            }
        }
    }

    private async Task<Mob> CreateNewMob(Mob.MobType type)
    {
        try
        {
            if (!_mobPrefabs.ContainsKey(type))
            {
                Debug.LogError($"No prefab found for mob type: {type}");
                return null;
            }

            var spawnTask = AssetLoader.Instance.Spawn(
                GameResourcePath.MobPPath(_mobPrefabs[type].name),
                transform.position,
                transform.rotation,
                _poolContainer
            );

            var spawnedObject = await spawnTask;
            if (spawnedObject == null)
            {
                Debug.LogError("Spawn returned null object");
                return null;
            }

            Mob newMob = spawnedObject.GetComponent<Mob>();
            if (newMob == null)
            {
                Debug.LogError("Spawned object doesn't have Mob component");
                return null;
            }

            newMob.gameObject.SetActive(false);
            _mobPools[type].Enqueue(newMob);
            return newMob;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Error creating mob: {e}");
            return null;
        }
    }

    public async Task<Mob> GetMob(Mob.MobType type, Vector3 position, Quaternion rotation)
    {
        if (!_mobPools.ContainsKey(type))
        {
            Debug.LogError($"No pool exists for mob type: {type}");
            return null;
        }

        Queue<Mob> pool = _mobPools[type];
        Mob mob = null;

        // More efficient pool check
        int attempts = 0;
        int maxAttempts = pool.Count;

        while (attempts < maxAttempts && pool.Count > 0)
        {
            attempts++;
            mob = pool.Dequeue();

            if (mob == null) continue;

            if (!mob.gameObject.activeSelf)
            {
                ActivateMob(mob, position, rotation);
                return mob;
            }

            pool.Enqueue(mob);
        }

        // Create new mob if needed
        mob = await CreateNewMob(type);
        if (mob != null)
        {
            ActivateMob(mob, position, rotation);
            
            // Update statistics
            _totalCreated[type]++;
            _activeCount[type]++;
            _peakActiveCount[type] = Mathf.Max(_peakActiveCount[type], _activeCount[type]);
        }

        return mob;
    }

    private void ActivateMob(Mob mob, Vector3 position, Quaternion rotation)
    {
        try
        {
            mob.gameObject.SetActive(true);
            mob.transform.SetPositionAndRotation(position, rotation);

            mob.StartPath();
        }
        catch
        {
            Debug.Log("cannot activate mob");
        }

    }

    public void ReturnMob(Mob mob)
    {
        if (mob == null) return;
        mob.transform.position = transform.position;
        Mob.MobType type = mob.Stats.Type;
        if (!_mobPools.ContainsKey(type))
        {
            Debug.LogError($"Attempting to return mob of unknown type: {type}");
            return;
        }

        mob.gameObject.SetActive(false);
        _mobPools[type].Enqueue(mob);
        _activeCount[type]--;
    }

    public void ExpandPool(Mob.MobType type, int additionalSize)
    {
        if (!_mobPools.ContainsKey(type))
        {
            Debug.LogError($"Cannot expand non-existent pool for mob type: {type}");
            return;
        }

        int currentPoolSize = _mobPools[type].Count + _activeCount[type];
        int neededSize = currentPoolSize + additionalSize;

        // Only create new mobs if we actually need more
        if (currentPoolSize < neededSize)
        {
            int mobsToCreate = neededSize - currentPoolSize;
            for (int i = 0; i < mobsToCreate; i++)
            {
                _ = CreateNewMob(type);
            }
        }
    }

    public int GetActiveCount(Mob.MobType type)
    {
        return _activeCount.ContainsKey(type) ? _activeCount[type] : 0;
    }

    public int GetPoolSize(Mob.MobType type)
    {
        return _mobPools.ContainsKey(type) ? _mobPools[type].Count : 0;
    }

    // Idle mobs only need releasing after MAX_INACTIVE_TIME, so checking once a second is plenty
    private const float CleanupInterval = 1f;
    private float _cleanupElapsed;
    private readonly List<Mob> _mobsToRemove = new List<Mob>();

    private void Update()
    {
        _cleanupElapsed += Time.deltaTime;
        if (_cleanupElapsed < CleanupInterval) return;
        CleanupInactiveMobs(_cleanupElapsed);
        _cleanupElapsed = 0;
    }

    private void CleanupInactiveMobs(float elapsed)
    {
        _mobsToRemove.Clear();

        foreach (var pool in _mobPools.Values)
        {
            foreach (var mob in pool)
            {
                if (!mob.gameObject.activeSelf)
                {
                    _inactiveTimers.TryGetValue(mob, out float idle);
                    idle += elapsed;
                    _inactiveTimers[mob] = idle;

                    if (idle >= MAX_INACTIVE_TIME)
                        _mobsToRemove.Add(mob);
                }
                else
                {
                    _inactiveTimers.Remove(mob);
                }
            }
        }

        foreach (var mob in _mobsToRemove)
            RemoveMobFromPool(mob);
    }

    private void RemoveMobFromPool(Mob mob)
    {
        Mob.MobType type = mob.Stats.Type;
        // Rotate through the queue once, dropping this mob (no LINQ / new queue allocation)
        Queue<Mob> pool = _mobPools[type];
        for (int i = pool.Count; i > 0; i--)
        {
            Mob m = pool.Dequeue();
            if (m != mob) pool.Enqueue(m);
        }
        _inactiveTimers.Remove(mob);
        AssetLoader.Instance.Release(mob.gameObject);
    }

    public void LogPoolStats()
    {
        foreach (var type in _mobPools.Keys)
        {
            Debug.Log($"Mob Type: {type}\n" +
                     $"Active: {_activeCount[type]}\n" +
                     $"Pool Size: {_mobPools[type].Count}\n" +
                     $"Peak Active: {_peakActiveCount[type]}\n" +
                     $"Total Created: {_totalCreated[type]}");
        }
    }

    public void TrimExcessPoolSize(Mob.MobType type, int targetSize)
    {
        if (!_mobPools.ContainsKey(type)) return;

        Queue<Mob> pool = _mobPools[type];
        while (pool.Count > targetSize)
        {
            Mob mob = pool.Dequeue();
            if (mob != null && !mob.gameObject.activeSelf)
            {
                AssetLoader.Instance.Release(mob.gameObject);
            }
        }
    }

    public void OptimizePoolSize(Mob.MobType type)
    {
        if (!_peakActiveCount.ContainsKey(type)) return;

        // Keep pool size at 120% of peak usage
        int targetSize = Mathf.CeilToInt(_peakActiveCount[type] * 1.2f);
        TrimExcessPoolSize(type, targetSize);
    }

    public void PrepareForWave(Dictionary<Mob.MobType, int> expectedMobs)
    {
        foreach (var kvp in expectedMobs)
        {
            Mob.MobType type = kvp.Key;
            int expectedCount = kvp.Value;

            // Ensure pool has enough capacity
            int currentTotal = GetPoolSize(type) + GetActiveCount(type);
            if (currentTotal < expectedCount)
            {
                ExpandPool(type, expectedCount - currentTotal);
            }
        }
    }
}