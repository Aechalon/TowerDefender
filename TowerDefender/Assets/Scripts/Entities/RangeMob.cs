using System.Collections;
using UnityEngine;

public class RangeMob : Mob
{
    const string ArrowProjectilePath = "Prefabs/Objects/EnemyArrow";
    [SerializeField] private bool _isMelee;

    public override void SetupMob()
    {
        IsMelee = _isMelee;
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
        DisableMovement(true);
      
        while (TargetGate != null)
        {      
            if(TargetGate.Health <= 0)
            {
                IsAttacking = false;
                DisableMovement(false); 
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
        IsAttacking = false;
        DisableMovement(false);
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
        if(other.gameObject.TryGetComponent(out Gate gate))
        {
            IsAttacking = false;
            DisableMovement(false);
            GetAggro(null);       
        }
    }

}
