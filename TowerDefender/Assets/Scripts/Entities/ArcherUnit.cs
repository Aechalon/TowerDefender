using Pathfinding;
using System.Collections;
using UnityEngine;

public class ArcherUnit : MonoBehaviour
{
    const string ArrowProjectilePath = "Prefabs/Objects/Arrow";
    public float AttackSpeed {  get; private set; }
    public Mob TargetMob;
    public Animator Animator { get; private set; }
    public AIPath AIPath { get; private set; }
    public bool IsAttacking { get; private set; }

    private void Start()
    {
        Animator = GetComponentInChildren<Animator>();
        AIPath = GetComponent<AIPath>();
        AIPath.OnTargetReachedDelegate += EventOnTargetReached;
        AIPath.OnNewTargetPath += EventOnNewDestination;
        #region ArcherBuff
        float attackSpeedBuff = Hero.ArcherHero.AttackSpeedBuff / Unit.Multiplier;
        float archerUpgrade = Unit.Archer.BaseAttackSpeed * (Player.Instance.GetUnitLevel(UnitLevelType.ArcherSpeed) * .1f);
        #endregion
        AttackSpeed = (Unit.Archer.BaseAttackSpeed - archerUpgrade) + attackSpeedBuff;
    }

    private void EventOnTargetReached() => PlayAnimator(AnimationState.Anim.Idle);
    private void EventOnNewDestination() => PlayAnimator(AnimationState.Anim.Walk);

    public void AnimEventSetMove(bool state) => AIPath.canMove = state;

    public void AttackTarget()
    {
        AIPath.canMove = false;
        if (TargetMob != null)     
            StartCoroutine(IEAttackTarget());
        
      
    }
    private IEnumerator IEAttackTarget()
    {
        IsAttacking = true;
        while(TargetMob != null || TargetMob.Health > 0)
        {
            if(TargetMob == null) yield break;
            transform.LookAt(TargetMob.transform.position);
            transform.eulerAngles = new Vector3(0, transform.eulerAngles.y, 0);
            Instantiate(Resources.Load<GameObject>(ArrowProjectilePath),
                   transform.position + new Vector3(0,.2f,0), Quaternion.identity)
                .GetComponent<Projectile>().SetTarget(TargetMob.transform, null);
            yield return new WaitForSeconds(AttackSpeed);
            yield return new WaitForSeconds(1);
        }
    }
    public void Die()
    {
        IsAttacking = false;
        GetComponent<Rigidbody>().isKinematic = false;
        PlayAnimator(AnimationState.Anim.Die);
        AIPath.canMove = false;
        Destroy(gameObject, 2f);

    }
    public void PlayAnimator(AnimationState.Anim state)
    {
        if(!IsAttacking)
        StartCoroutine(IEPlayAnimator(state));
        else
        StartCoroutine(IEPlayAnimator(AnimationState.Anim.AttackA));
    }

    private IEnumerator IEPlayAnimator(AnimationState.Anim state)
    {
        yield return new WaitUntil(() => AIPath.canMove);
        Animator.Play(state.ToString());
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.TryGetComponent(out Mob mob))
        {
            TargetMob = mob;
            PlayAnimator(AnimationState.Anim.AttackA);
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
                AIPath.canMove = true;
                IsAttacking = false;
                PlayAnimator(AnimationState.Anim.Walk);
                TargetMob = null;
            }    
        }

    }

}
