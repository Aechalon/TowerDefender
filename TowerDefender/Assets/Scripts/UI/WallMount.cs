// using Pathfinding;
// using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
public class WallMount : MonoBehaviour
{
    public int ID;
    public int[] DeployedArcher{  get; private set; }
    public bool MountSelected;

    public Transform[] patrolPoint {  get; private set; }
    private void Awake()
    {
        DeployedArcher = DefaultGameSettings.DefaultArcherMount;
        List<Transform> childList = new List<Transform>();
        foreach (Transform child in gameObject.transform)
            if(transform != child)
            childList.Add(child);
        patrolPoint = childList.ToArray();

    }
    private void Start()
    {
        RetrieveLastData();
    }
    public void RetrieveLastData()
    {
        for(int i = 0; i < Player.Instance.ArcherMount[ID]; i++)
        {
            Instantiate(Resources.Load<GameObject>(
                GameResourcePath.ArcherUnitPPath),
            transform.GetChild(Random.Range(0, transform.childCount - 1)).position,
            transform.rotation).GetComponent<ArcherUnit>().SetPatrolPoint(patrolPoint);
        }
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
        Player.Instance.SetPlayerOnMenu(true);

        // Pay and record the mount before any await, so the gold is deducted immediately
        // (and repeated clicks can't buy multiple units with the same gold)
        GateUnit.AddWallMount(ID, type);
        Player.Instance.RemoveGold(Unit.Archer.BaseCost);
        UIHandler.Instance.GetText(UIContent.Content.Gold).RefreshText();

        switch (type)
        {
            case 0:
                (await AssetLoader.Instance.Spawn(
                    GameResourcePath.ArcherUnitPPath,
                    transform.GetChild(Random.Range(0, transform.childCount - 1))
                 .position,
                 transform.rotation))
                    .GetComponent<ArcherUnit>().SetPatrolPoint(patrolPoint);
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

}
