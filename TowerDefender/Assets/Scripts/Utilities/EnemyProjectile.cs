using UnityEngine;

public class EnemyProjectile : Projectile
{
    public Gate TargetGate { get; private set; }

    public void SetTargetGate(Gate targetGate) => TargetGate = targetGate;

    public override void Update()
    {
        if (TargetGate == null) return;
        if (IsLinear)
        {
            transform.position = Vector3.MoveTowards(transform.position, Target, ProjectileData.ProjectileSpeed * Time.deltaTime);
            transform.LookAt(Target);
        }
        if (Vector3.Distance(transform.position, Target) < DistanceHit)
        {
            TargetGate.TakeDamage(Mathf.RoundToInt(Damage));
            SetLiveProjectile(false);
        }
    }
}