using UnityEngine;
using System.Collections;

public class MeleeMob : Mob
{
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
            yield return new WaitForSeconds(Stats.AttackSpeed / 2);
        }

        ContinueDestination();
    }

    public virtual void DealDamage()
    {
        if(TargetGate == null) return;  
        TargetGate.TakeDamage(Stats.Damage);
    }

}
