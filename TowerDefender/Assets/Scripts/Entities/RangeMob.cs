using System.Collections;
using UnityEngine;

public class RangeMob : Mob
{
    const string ArrowProjectilePath = "Prefabs/Objects/EnemyArrow";

    [SerializeField] private bool MeleeMob;

    public override void SetupMob()
    {
        IsMelee = MeleeMob;
        Health = BaseMob.Range.BaseHealth;
        Damage = BaseMob.Range.BaseDamage;
        Speed = BaseMob.Range.BaseSpeed;
        AttackSpeed = BaseMob.Range.BaseAttackSpeed;
        AttackRange =  BaseMob.Range.BaseAttackRange;
    }
    public void AttackTarget()
    {
        if (TargetGate != null)
            StartCoroutine(IEAttackTarget());

    }
    private IEnumerator IEAttackTarget()
    {
        IsAttacking = true;
        while (TargetGate != null)
        {      
            if(TargetGate.Health <= 0)
            {
                GetAggro(null);
                yield break;
            }
            yield return new WaitUntil(() => !IsStunned);
            EnemyProjectile projectile = Instantiate(Resources.Load<GameObject>(ArrowProjectilePath),
                   transform.position + new Vector3(0, .2f, 0), Quaternion.identity).GetComponent<EnemyProjectile>();
            projectile.SetTarget(TargetGate.transform, Damage);
            PlayAnimator(AnimationState.Anim.AttackA);
            projectile.GetComponent<EnemyProjectile>().Launch(transform);
            yield return new WaitForSeconds(AttackSpeed);
            yield return new WaitForSeconds(1);
        }
        GetAggro(null);
    }

    public override void Die()
    {
        Player.Instance.AddCoin(BaseMob.Range.BaseGoldDrop);
        Player.Instance.GoldText.RefreshText();
        base.Die();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.TryGetComponent(out Gate gate))
        {
            GetAggro(gate);   
            AttackTarget();
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.TryGetComponent(out Gate gate))
        {
            GetAggro(null);
        }
    }


}
