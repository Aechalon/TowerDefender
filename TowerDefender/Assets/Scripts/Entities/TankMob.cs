using System.Collections;
using UnityEngine;

public class TankMob : Mob
{
    [SerializeField] private bool MeleeMob;

    public override void SetupMob()
    {
        IsMelee = MeleeMob;
        Health = BaseMob.Tank.BaseHealth;
        Damage = BaseMob.Tank.BaseDamage;
        Speed = BaseMob.Tank.BaseSpeed;
        AttackSpeed = BaseMob.Tank.BaseAttackSpeed;
        AttackRange = BaseMob.Tank.BaseAttackRange;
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
        if (collision.gameObject.TryGetComponent(out Gate gate))
        {
            GetAggro(gate);
            StartCoroutine(AttackTarget());
        }
    }



}
