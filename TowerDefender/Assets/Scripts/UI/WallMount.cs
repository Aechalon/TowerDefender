using Pathfinding;
using System.Collections;
using UnityEngine;
public class WallMount : MonoBehaviour
{
    public static string ArcherUnitPrefabPath = "Prefabs/Unit/ArcherUnit";
    public void SpawnArcherUnit()
    {
        StartCoroutine(IESpawnArcherUnit());
    }
    private IEnumerator IESpawnArcherUnit()
    {
        Player.Instance.SetPlayerOnMenu(true);
        Patrol patrol = Instantiate(Resources.Load<GameObject>(ArcherUnitPrefabPath),
                      transform.GetChild(Random.Range(0, transform.childCount - 1)).position,
                      transform.rotation).GetComponent<Patrol>();
        patrol.targets = transform.GetComponentsInChildren<Transform>();
        yield return new WaitForSeconds(.3f);
        Player.Instance.RemoveCoin(ArcherUnit.Cost);
        Player.Instance.GoldText.RefreshText();
        Player.Instance.SetPlayerOnMenu(false);
    }
}
