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
        Vector3 projectileOrigin = transform.position + AttackOffset;
        SFXDie = await AssetLoader.Instance.AddSound(gameObject, GameResourcePath.SFXArcherDiePath, false);
        Projectile = (await AssetLoader.Instance.Spawn(GameResourcePath.EnemyArrowProjectilePPath, projectileOrigin, Quaternion.identity)).GetComponent<EnemyProjectile>();
        Projectile.gameObject.SetActive(false);
    }
    public override void Shoot()
    {
        if (TargetGate == null) return;
        PlayAnimator(CharacterAnimationState.Anim.AttackA);
        Vector3 projectileOrigin = transform.position + AttackOffset;
          
        Projectile.SetTargetGate(TargetGate);
        Projectile.SetOrigin(projectileOrigin);
        Projectile.gameObject.SetActive(true);
        Projectile.SetTarget(TargetGate.transform.position + TargetOffset, true);
        Projectile.SetDamage(Stats.Damage, false);
        Stats.Attacked = false;
    }
}
