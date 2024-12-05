using Pathfinding;
using UnityEngine;

public class Mob : MonoBehaviour
{
    [SerializeField] private Transform target;
    private AIPath ai;
    private void Awake()
    {
        ai = GetComponent<AIPath>();
        ai.destination = target.transform.position;
    }


}
