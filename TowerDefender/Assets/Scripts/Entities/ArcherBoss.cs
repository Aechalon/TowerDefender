using System.Threading.Tasks;
using UnityEngine;

public class ArcherBoss : RangeBoss
{
    public override void SetupBoss()
    {
        Stats = BossMob.Archer.Class();
        base.SetupBoss();
    }
    public override async void Start()
    {
        await InitializeAsync();
        base.Start();
    }
    protected async Task InitializeAsync()
    {
        Vector3 projectileOrigin = transform.position + AttackOffset;
        SFXDie = await AssetLoader.Instance.AddSound(gameObject, GameResourcePath.SFXTankDiePath, false);

        Projectile = (await AssetLoader.Instance.Spawn(GameResourcePath.SkillFrozenArrowPPath)).GetComponent<EnemyProjectile>();
        VFXPassive = (await AssetLoader.Instance.Spawn(GameResourcePath.VFXAttackPPath, parent: transform)).GetComponent<ParticleSystem>();
        Projectile.SetOrigin(projectileOrigin);
        Projectile.gameObject.SetActive(false);
        VFXPassive.Stop();
    }
    public override void SetPassive()
    {
        PassiveCol.Owner = this;
        PassiveCol.Duration = BossMob.Knight.PassiveDuration;
        PassiveCol.MaxRadius = Mathf.RoundToInt(BossMob.Knight.PassiveRange);
        PassiveCol.Buff = BossMob.Knight.Buff;
        PassiveCol.SFXPath = GameResourcePath.SFXKnightScreamPath;
    }
  
}

