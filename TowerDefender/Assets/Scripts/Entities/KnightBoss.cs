using System.Threading.Tasks;
using UnityEngine;

public class KnightBoss : MeleeBoss
{
    public override void SetupBoss()
    {
        Stats = BossMob.Knight.Class();

        base.SetupBoss();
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
        VFXPassive = (await AssetLoader.Instance.Spawn(GameResourcePath.VFXAttackPPath, parent: transform))
            .GetComponent<ParticleSystem>();
        AOESkill.gameObject.SetActive(false);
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

    public override void Attack(bool withinRange)
    {
        if (Stats.OnTaunt) return;
        AttackType = Mathf.RoundToInt(Random.Range(0, AttackTypeRange.z)); // 10
        PlayAnimator(AttackType < AttackTypeRange.x ? CharacterAnimationState.Anim.AttackA  // 6
            : AttackType < AttackTypeRange.y ?  // 8
            CharacterAnimationState.Anim.AttackB
            : CharacterAnimationState.Anim.AttackC);
        if (AttackType < AttackTypeRange.y) return;
        if (TargetGate == null) return;
        AttackCoroutine ??= StartCoroutine(IECastSpell(.6f));
    }

    public override void SkillEffect()
    {
        foreach (ArcherUnit archer in TargetGate.Archer)
            archer.Die();
    }

    public override void DealDamage()
    {
        TargetGate.TakeDamage(AttackType < AttackTypeRange.x? Stats.Damage : Stats.Damage * Mathf.RoundToInt(Stats.SkillDamage));
    }
}
