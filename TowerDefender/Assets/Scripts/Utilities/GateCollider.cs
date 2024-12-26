using UnityEngine;

public class GateCollider : MonoBehaviour
{
    public Gate Owner {  get; private set; }

    public void SetOwner(Gate gate) => Owner = gate;

    public void OnTriggerEnter(Collider collision)
    {
        if (collision.TryGetComponent(out Mob mob))
        {
            if(!Owner.TargetPool.Contains(mob)) 
            Owner.TargetPool.Add(mob);
            mob.GetAggro(Owner);
            StartCoroutine(Owner.IEStartShoot());
        }
    }

}
