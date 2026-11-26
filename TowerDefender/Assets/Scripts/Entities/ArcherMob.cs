using System.Threading.Tasks;
using UnityEngine;

public class ArcherMob : RangeMob
{
    public override void SetupMob()
    {
        Stats = BaseMob.Archer.Class();
        base.SetupMob();
    }
    public override async void Start()
    {
        await InitializeAsync();
        base.Start();
    }
    protected async Task InitializeAsync()
    {
        SFXDie = await AssetLoader.Instance.AddSound(gameObject, GameResourcePath.SFXArcherDiePath, false);
        await ProjectilePool.Instance.Preload(GameResourcePath.EnemyArrowProjectilePPath);
    }
    public override void Shoot()
    {
        if (TargetGate == null) return;
        EnemyProjectile arrow = ProjectilePool.Instance.Get<EnemyProjectile>(GameResourcePath.EnemyArrowProjectilePPath);
        if (arrow == null)
        {
            Stats.Attacked = false;
            return;
        }

        PlayAnimator(CharacterAnimationState.Anim.AttackA);
        Vector3 projectileOrigin = transform.position + AttackOffset;

        arrow.SetTargetGate(TargetGate);
        arrow.SetOrigin(projectileOrigin);
        arrow.SetTarget(TargetGate.transform.position + TargetOffset, true);
        arrow.SetDamage(Stats.Damage, false);
        Stats.Attacked = false;
    }
}
