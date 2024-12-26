using System.Collections;
using UnityEngine;

public class MeleeMob : Mob
{
    [SerializeField] private bool Melee;

    public override void SetupMob()
    {
        IsMelee = Melee;
        Health = BaseMob.Melee.BaseHealth;
        Damage = BaseMob.Melee.BaseDamage;
        Speed = BaseMob.Melee.BaseSpeed;
        AttackSpeed = BaseMob.Melee.BaseAttackSpeed;
        AttackRange = BaseMob.Melee.BaseAttackRange;
    }

    private IEnumerator AttackTarget()
    {
        while (TargetGate != null)
        {
            if (TargetGate.Health <= 0)
            {
                GetAggro(null);
                yield break;
            }
            yield return new WaitUntil(() => !IsStunned);
            int attackType = Random.Range(0, 4);
            PlayAnimator(attackType < 2 ? AnimationState.Anim.AttackA : AnimationState.Anim.AttackB);
            TargetGate.TakeDamage(Damage);
            yield return new WaitForSeconds(AttackSpeed);

        }
        GetAggro(null);
    }
    public override void Die()
    {
        Player.Instance.AddCoin(BaseMob.Range.BaseGoldDrop);
        Player.Instance.GoldText.RefreshText();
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
    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.TryGetComponent(out Gate gate))
        {
            GetAggro(null);
        }
    }

}
