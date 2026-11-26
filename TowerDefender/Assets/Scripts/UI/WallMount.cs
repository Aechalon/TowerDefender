using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
public class WallMount : MonoBehaviour
{
    public int ID;
    public int[] DeployedArcher{  get; private set; }
    public bool MountSelected;

    [Tooltip("Parent object whose direct children are this mount's patrol points")]
    [SerializeField] private Transform _patrolPointsParent;

    // Spawned units walk these as checkpoints (CheckpointPatrol), no A* needed
    public Transform[] patrolPoint {  get; private set; }

    private WallMountManager _manager;

    // Limit comes from the WallMountManager this mount sits under, so every mount shares it
    public int MaxArchers => _manager != null ? _manager.MaxArchersPerMount : WallMountManager.DefaultMaxArchers;
    public int ArcherCount => Player.Instance.ArcherMount[ID];
    public bool IsFull => ArcherCount >= MaxArchers;

    private void Awake()
    {
        DeployedArcher = DefaultGameSettings.DefaultArcherMount;
        _manager = GetComponentInParent<WallMountManager>();
        if (_manager == null) _manager = WallMountManager.Instance;

        List<Transform> childList = new List<Transform>();
        if (_patrolPointsParent != null)
        {
            foreach (Transform child in _patrolPointsParent)
                childList.Add(child);
        }
        else
        {
            // Fallback for mounts not set up yet: direct children, minus the click colliders
            Debug.LogWarning($"WallMount '{name}': assign Patrol Points Parent.", this);
            foreach (Transform child in transform)
                if (!child.TryGetComponent(out Collider _))
                    childList.Add(child);
        }
        patrolPoint = childList.ToArray();
    }
    private void Start()
    {
        _ = RetrieveLastData();
    }
    // Respawns the archers saved on this mount, up to the current limit
    public async Task RetrieveLastData()
    {
        int count = Mathf.Min(ArcherCount, MaxArchers);
        for(int i = 0; i < count; i++)
            await SpawnArcher();
    }
    public async void SpawnUnit(int type)
    {
        // Awaited inside try/catch so spawn errors are logged instead of silently dropped
        try
        {
            await SpawnArcherUnit(type);
        }
        catch (System.Exception e)
        {
            Debug.LogException(e);
        }
    }
    private async Task SpawnArcherUnit(int type)
    {
        // Only the archer (type 0) exists so far; don't charge for mount types with no unit yet
        if (type != 0)
        {
            Debug.LogWarning($"WallMount: mount type {type} has no unit yet, purchase skipped.");
            return;
        }
        if (IsFull)
        {
            Debug.LogWarning($"WallMount '{name}': already has {MaxArchers} archers, purchase skipped.");
            return;
        }

        Player.Instance.SetPlayerOnMenu(true);

        // Pay and record the mount before any await, so the gold is deducted immediately
        // (and repeated clicks can't buy multiple units with the same gold)
        GateUnit.AddWallMount(ID, type);
        Player.Instance.RemoveGold(Unit.Archer.BaseCost);
        UIHandler.Instance.GetText(UIContent.Content.Gold).RefreshText();

        switch (type)
        {
            case 0:
                await SpawnArcher();
                break;
            case 1:
                break;
            case 2:
                break;
            case 3:
                break;
        }
        // Awaitable is driven by Unity's player loop, unlike Task.Delay which needs a timer thread (not available on Web)
        await Awaitable.WaitForSecondsAsync(2f);
        Player.Instance.SetPlayerOnMenu(false);
    }

    private async Task SpawnArcher()
    {
        Vector3 spawnPosition = patrolPoint[Random.Range(0, patrolPoint.Length)].position;
        GameObject archer = await AssetLoader.Instance.Spawn(GameResourcePath.ArcherUnitPPath, spawnPosition, transform.rotation);
        if (archer != null)
            archer.GetComponent<ArcherUnit>().SetPatrolPoint(patrolPoint);
    }

}
