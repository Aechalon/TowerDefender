using System.Threading.Tasks;
using UnityEngine;

public class KnightBoss : MeleeBoss
{
    public override async Task SetupBossAsync()
    {
        Stats = BossMob.Knight.Class();
        await base.SetupBossAsync();
    }
    public override async void Start()
    {
        await InitializeAsync();
        base.Start();
    }
    protected async Task InitializeAsync()
    {
        SFXDie = await AssetLoader.Instance.AddSound(gameObject, GameResourcePath.SFXTankDiePath, false);

        AOESkill = (await AssetLoader.Instance.Spawn(GameResourcePath.SkillSoulStealPPath))
            .GetComponent<SkillSphereAOE>();
        VFXPassive = (await AssetLoader.Instance.Spawn(GameResourcePath.VFXAttackPPath, transform.position,
        transform.rotation, transform))
            .GetComponent<ParticleSystem>();
            
        if (AOESkill != null)
            AOESkill.gameObject.SetActive(false);
          
        if (VFXPassive != null)
            VFXPassive.Stop();
    }
    public override void SetPassive()
    {
        if (PassiveCol == null) return;
        
        PassiveCol.Owner = this;
        PassiveCol.Duration = BossMob.Knight.PassiveDuration;
        PassiveCol.MaxRadius = Mathf.RoundToInt(BossMob.Knight.PassiveRange);
        PassiveCol.Buff = BossMob.Knight.Buff;
        PassiveCol.SFXPath = GameResourcePath.SFXKnightScreamPath;
    }

    public override void Attack(bool withinRange)
    {
        if (Stats.OnTaunt || !gameObject.activeInHierarchy) return;
        AttackType = Mathf.RoundToInt(Random.Range(0, AttackTypeRange.z)); // 10
        PlayAnimator(AttackType < AttackTypeRange.x ? CharacterAnimationState.Anim.AttackA  // 6
            : AttackType < AttackTypeRange.y ?  // 8
            CharacterAnimationState.Anim.AttackB
            : CharacterAnimationState.Anim.AttackC);
        // Handle special attacks
        if (AttackType < AttackTypeRange.y) return;
        if (TargetGate == null) return;
        AttackCoroutine ??= StartCoroutine(IECastSpell(.6f));
    }

    public override void SkillEffect()
    {
        if (TargetGate == null || TargetGate.Archer == null) return;
        
        foreach (ArcherUnit archer in TargetGate.Archer)
        {
            if (archer == null) continue;
            archer.Die();
        }
    }

    public override void DealDamage()
    {
        if (TargetGate == null) return;
        
        TargetGate.TakeDamage(AttackType < AttackTypeRange.x? Stats.Damage : Stats.Damage * Mathf.RoundToInt(Stats.SkillDamage));
    }
}
