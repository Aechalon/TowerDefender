using Pathfinding;
using System.Collections;
using UnityEngine;

public class ArcherUnit : MonoBehaviour
{
    public static int Cost = 20;
    const string ArrowProjectilePath = "Prefabs/Objects/Arrow";
    public float AttackRange {  get; private set; } 
    public float AttackSpeed { get; private set; }
    public Mob TargetMob;
    public Animator Animator { get; private set; }
    public AIPath AIPath { get; private set; }
    public bool StopMoving { get; private set; }
    public bool IsAttacking { get; private set; }


    private void Awake()
    {
        Animator = GetComponentInChildren<Animator>();
        AIPath = GetComponent<AIPath>();
    }
    private void Start()
    {
       
        AIPath.OnTargetReachedDelegate += EventOnTargetReached;
        AIPath.OnNewTargetPath += EventOnNewDestination;

        #region ArcherBuff
        float archerSpeedUpgrade = Unit.Archer.BaseAttackSpeed * (Player.Instance.GetUnitLevel(UnitLevelType.ArcherSpeed) * .1f);
        float archerDamageUpgrade = Unit.Archer.BaseDamage * (Player.Instance.GetUnitLevel(UnitLevelType.ArcherDamage) * .1f);
        #endregion
        AttackRange = Unit.Archer.BaseAttackRange;
        GetComponent<SphereCollider>().radius = AttackRange;
        AttackSpeed = (Unit.Archer.BaseAttackSpeed - archerSpeedUpgrade);
    }

    private void EventOnTargetReached()
    {
        if (IsAttacking) return;
        PlayAnimator(AnimationState.Anim.Idle);
    }
    private void EventOnNewDestination()
    {
        if (IsAttacking) return;
        PlayAnimator(AnimationState.Anim.Walk);
    }

    public void AnimEventSetMove(bool state) => AIPath.canMove = state;

    public void AttackTarget()
    {
        if (TargetMob != null)     
            StartCoroutine(IEAttackTarget());
        
      
    }
    private IEnumerator IEAttackTarget()
    {
        DisableMovement(true);
        IsAttacking = true;
        while (TargetMob != null || IsAttacking)
        {
            if (TargetMob.Health <= 0
                || AttackRange < Vector3.Distance(transform.position, TargetMob.transform.position))
            {
                IsAttacking = false;
                DisableMovement(false);
                yield break;
            }
             
            PlayAnimator(AnimationState.Anim.AttackA);
            transform.LookAt(TargetMob.transform.position);
            transform.eulerAngles = new Vector3(0, transform.eulerAngles.y, 0);
            Instantiate(Resources.Load<GameObject>(ArrowProjectilePath),
                   transform.position + new Vector3(0,.2f,0), Quaternion.identity)
                .GetComponent<Projectile>().SetTarget(TargetMob.transform, null);
            yield return new WaitForSeconds(AttackSpeed);
            yield return new WaitForSeconds(1);
        }
        IsAttacking = false;
        DisableMovement(false);
    }
    public void Die()
    {
        GetComponent<Rigidbody>().isKinematic = false;
        PlayAnimator(AnimationState.Anim.Die);
        DisableMovement(true);
        IsAttacking= false;
        Destroy(gameObject, 2f);

    }
    public void DisableMovement(bool state)
    { 
        StopMoving = state;
        AIPath.canMove = !state;
        if (IsAttacking) return;
        PlayAnimator(state ? AnimationState.Anim.Idle : AnimationState.Anim.Walk);
    }
    public void PlayAnimator(AnimationState.Anim state)
    {
        Animator.Play(state.ToString());
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.TryGetComponent(out Mob mob))
        {
            TargetMob = mob;
            AttackTarget();
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out Mob mob))
        {
            if(mob == TargetMob)
            {
                StopCoroutine(IEAttackTarget());
                DisableMovement(false);
                IsAttacking = false;
                TargetMob = null;
            }    
        }

    }

}
