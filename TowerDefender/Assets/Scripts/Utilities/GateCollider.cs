using UnityEngine;

public class GateCollider : MonoBehaviour
{
    public Gate Owner { get; private set; }

    public void SetOwner(Gate gate) => Owner = gate;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Mob mob))
        {
            if (Owner == null) return;
            mob.AttackTarget(Owner);
            if (!Owner.TargetPool.Contains(mob))
            {
                Owner.TargetPool.Add(mob);
                Owner.StartTargetPoolCheck(); // Start checking if not already running
            }
        }
    }

}