using System.Collections;
using System.Threading.Tasks;
using UnityEngine;

public class RangeBoss : Boss
{
    public SkillFrozenArrow SkillProjectile { get; private set; }

    public void SetSkillProjectile(SkillFrozenArrow skill) => SkillProjectile = skill;
    
    public override IEnumerator IEAttackTarget(Gate gate)
    {
        Stats.IsAttacking = true;
        EnemyUnit = Player.Instance.PlayerUnit[gate.GateID];
        SetTargetGate(gate);

        StartTargetChecker(gate.transform, 1f);

        WaitForSeconds attackDelay = new WaitForSeconds(Stats.AttackSpeed);
        WaitForSeconds attackRecovery = new WaitForSeconds(Stats.AttackSpeed / 2);
        transform.LookAt(TargetGate.transform.position);
        while (Stats.IsAttacking && TargetGate != null
            && !Stats.HasDied)
        {
            if (VFXAttack != null)
                VFXAttack.Play();

            PlayAnimator(CharacterAnimationState.Anim.Reload);
            yield return attackDelay;

            bool immobilized = Stats.IsStunned
                || !Stats.IsWithinRange || Stats.IsBlind;
            if (immobilized) continue;

            if (TargetGate.HealthBar == null)
                break;
            yield return WaitForAttackReset;
            Stats.Attacked = true;
            Attack(Stats.IsWithinRange);
            if (VFXAttack != null)
                VFXAttack.Stop();
            yield return attackRecovery;
        }

        ContinueDestination();
    }
    
    public async Task SpawnDefaultArrow()
    {
        Vector3 projectileOrigin = transform.position + AttackOffset;
        Projectile = (await AssetLoader.Instance.Spawn(GameResourcePath.EnemyArrowProjectilePPath, projectileOrigin, Quaternion.identity))
            .GetComponent<EnemyProjectile>();

    }

    public virtual void Shoot()
    {
        if (TargetGate == null || !gameObject.activeInHierarchy) return;
        PlayAnimator(CharacterAnimationState.Anim.AttackA);
        Vector3 projectileOrigin = transform.position + AttackOffset;
        AttackType = Mathf.RoundToInt(Random.Range(0, AttackTypeRange.z));
        if (Projectile == null)
        {
            _ = SpawnDefaultArrow();
            return; // Exit early if Projectile is null, it will be set up in the next call
        }
        EnemyProjectile Arrow = Projectile;
        if (AttackType < AttackTypeRange.x && SkillProjectile != null)
        {
            Entity frozenArrowStats = new Entity()
            {
                AttackSpeed = Stats.SkillDamage,
            };
            SkillProjectile.SetStat(frozenArrowStats, Stats.SkillDuration);

            Arrow = SkillProjectile;
            StartCoroutine(IECastSpell(0));
        }
        Arrow.SetTargetGate(TargetGate);
        Arrow.SetOrigin(projectileOrigin);
        Arrow.gameObject.SetActive(true);
        Arrow.SetTarget(TargetGate.transform.position + TargetOffset, true);
        Arrow.SetDamage(Stats.Damage, false);
        Stats.Attacked = false;
    }

    public override IEnumerator IECastSpell(float delay)
    {
        if (VFXPassive == null || !gameObject.activeInHierarchy) yield break;
        
        VFXPassive.Play();
        yield return WaitCache.Seconds(delay);
        VFXPassive.Stop();
    }

    public override IEnumerator IETaunt()
    {
        if (PassiveCol == null || !gameObject.activeInHierarchy) yield break;
        
        PassiveCol.gameObject.SetActive(true);
        DisableMovement(true);
        if (PassiveCol.SFX != null)
            PassiveCol.SFX.Play();
        
        PlayAnimator(CharacterAnimationState.Anim.Taunt);
        
        // Wait for taunt duration based on boss stats
        yield return WaitCache.Seconds(Stats.PassiveDuration);
        
        DisableMovement(false);
        PassiveCol.gameObject.SetActive(false);
        
        // Reset the taunt flag after taunt completes
        Stats.OnTaunt = false;
        // Don't restart IEPerformTaunt here to avoid recursive loop
    }

    public override void Attack(bool withinRange)
    {
        if (TargetGate == null) return;
        transform.LookAt(TargetGate.transform.position, Vector3.up);
        Shoot();
    }
}
