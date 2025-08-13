using System.Threading.Tasks;
using UnityEngine;

public class ArcherBoss : RangeBoss
{
    public override async Task SetupBossAsync()
    {
        Stats = BossMob.Archer.Class();
        await base.SetupBossAsync();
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
        VFXPassive = (await AssetLoader.Instance.Spawn(GameResourcePath.VFXAttackPPath, transform.position,
        transform.rotation, transform)).GetComponent<ParticleSystem>();
        
        if (Projectile != null)
        {
            Projectile.SetOrigin(projectileOrigin);
            Projectile.gameObject.SetActive(false);
            
            // Set the SkillProjectile for RangeBoss to use
            SetSkillProjectile(Projectile.GetComponent<SkillFrozenArrow>());
        }
        
        if (VFXPassive != null)        
            VFXPassive.Stop();
        
    }
    public override void SetPassive()
    {
        if (PassiveCol == null) return;
        
        PassiveCol.Owner = this;
        PassiveCol.Duration = BossMob.Archer.PassiveDuration;
        PassiveCol.MaxRadius = Mathf.RoundToInt(BossMob.Archer.PassiveRange);
        PassiveCol.Buff = BossMob.Archer.Buff;
        PassiveCol.SFXPath = GameResourcePath.SFXKnightScreamPath;
    }
  
}

