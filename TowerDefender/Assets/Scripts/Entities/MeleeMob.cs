using System.Collections;
using UnityEngine;

public class MeleeMob : Mob
{
    [SerializeField] private bool _isMelee;

    public override void SetupMob(bool isMelee)
    {
        base.SetupMob(isMelee);
    }

    private IEnumerator AttackTarget()
    {
        DisableMovement(true);
        while (TargetGate.Health > 0)
        {
            yield return new WaitUntil(() => !IsStunned);
            int attackType = Random.Range(0, 4);
            PlayAnimator(attackType < 2 ? AnimationState.Anim.AttackA : AnimationState.Anim.AttackB);
            TargetGate.TakeDamage(Damage);
            yield return new WaitForSeconds(AttackSpeed);

        }
        if(TargetGate.Health <= 0)
        {
            DisableMovement(false);
            yield return null;
        }

    }
    public override void Die()
    {   
        if (TargetGate != null) 
        TargetGate.ReleaseFromPool(this);
        base.Die();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.TryGetComponent(out Gate gate))
        {
            GetAggro(gate);
            StartCoroutine(AttackTarget());
        }
    }



}
