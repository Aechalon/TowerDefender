using System.Collections;
using UnityEngine;

public class MeleeBoss : Boss
{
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

    public override void PerformTaunt()
    {
        if (Stats.OnTaunt || !gameObject.activeInHierarchy) return;
        base.PerformTaunt();
        StartCoroutine(IETaunt());
    }

    public override IEnumerator IECastSpell(float delay)
    {
        bool canCast = TargetGate != null && VFXPassive != null && AOESkill != null && gameObject.activeInHierarchy;
        if (!canCast) yield break;
        
        Vector3 spawnArea = TargetGate.transform.position + AttackOffset;
        VFXPassive.Play();
        yield return WaitCache.Seconds(delay);
        if (TargetGate == null) yield break;
        AOESkill.gameObject.SetActive(true);
        AOESkill.transform.position = spawnArea;
        AOESkill.SetTarget(spawnArea, false);
        SkillEffect();

        VFXPassive.Stop();
        AttackCoroutine = null;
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

    public virtual void SkillEffect() { }
}
