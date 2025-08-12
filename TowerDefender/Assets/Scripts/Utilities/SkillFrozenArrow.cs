using UnityEngine;

public class SkillFrozenArrow : EnemyProjectile
{
    public override void Update()
    {
        if (!IsLinear) return;
        if (TargetGate == null) return;
        transform.position = Vector3.MoveTowards(transform.position, Target, ProjectileData.ProjectileSpeed * Time.deltaTime);
        transform.LookAt(Target);
        if (Vector3.Distance(transform.position, Target) < DistanceHit)
        {
            TargetGate.TakeDamage(Mathf.RoundToInt(Damage));
            foreach (ArcherUnit archer in TargetGate.Archer)
                if (archer != null)
                    archer.ModifyStats(ProjectileStats, Duration);
            foreach (CannonUnit cannon in TargetGate.Cannon)
                if (cannon != null)
                    cannon.ModifyStats(ProjectileStats, Duration);
            if (TargetGate.HeroUnit != null)
                TargetGate.HeroUnit.ModifyStats(ProjectileStats, Duration);
            SetLiveProjectile(false);
        }
    }

}
