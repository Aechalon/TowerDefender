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
    public void SpawnUnit(int type)
    {
        _ = SpawnArcherUnit(type);
    }
    private async Task SpawnArcherUnit(int type)
    {
        Player.Instance.SetPlayerOnMenu(true);
 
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
        await Task.Delay(2000);
        GateUnit.AddWallMount(ID, type);
        Player.Instance.RemoveGold(Unit.Archer.BaseCost);
        UIHandler.Instance.GetText(UIContent.Content.Gold).RefreshText();
        Player.Instance.SetPlayerOnMenu(false);
    }

}
