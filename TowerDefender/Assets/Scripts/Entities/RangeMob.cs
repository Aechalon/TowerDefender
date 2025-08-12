using UnityEngine;
using System.Collections;

public class RangeMob : Mob
{
    public override void Attack(bool withinRange)
    {
        Shoot();
    }

    public virtual void Shoot() {}

    public virtual IEnumerator IESpawnProjectile(float delay) { yield break; }

    public override IEnumerator IEAttackTarget(Gate gate)
    {
        Stats.IsAttacking = true;
        EnemyUnit = Player.Instance.PlayerUnit[gate.GateID];
        SetTargetGate(gate);

        StartCoroutine(IETargetChecker(gate.transform, 1f));

        WaitForSeconds attackDelay = new WaitForSeconds(Stats.AttackSpeed);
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
            yield return new WaitUntil(() => !Stats.Attacked);
            Stats.Attacked = true;
            Attack(Stats.IsWithinRange);
            if (VFXAttack != null)
                VFXAttack.Stop();
        }

        ContinueDestination();
    }

    public virtual void ResetAttack()
    {
        Stats.Attacked = false;
    }


}
