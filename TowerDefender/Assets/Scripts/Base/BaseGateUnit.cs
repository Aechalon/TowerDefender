using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Pathfinding;
using System.Threading.Tasks;


public class BaseGateUnit : MonoBehaviour
{

    public Entity Stats;
 
    public List<Mob> TargetPool = new List<Mob>();

    public CharacterAnimationState.Anim CurrentAnimationState { get; private set; }

    public bool ModifiedStats { get; private set; }
    protected Gate Gate;
    protected Mob TargetMob;
    protected Projectile Projectile;
    protected AudioSource SFXShoot;
    protected AudioSource SFXDie;
    protected ParticleSystem VFXRegen;
    protected GameObject VFXShoot;
    protected AILerp AILerp;
    protected Patrol Patrol;
    protected Animator Animator;

    // Add these fields to cache coroutines
    protected Coroutine attackCoroutine;
    protected Coroutine targetPoolCheckCoroutine;
    protected Coroutine modifyStatsCoroutine;

    public void SetGate(Gate gate) => Gate = gate;
    public virtual void Shoot() { }

    protected virtual async Task InitializeAsync()
    {
        await Task.CompletedTask;
    }

    private async Task InitializeAssets()
    {
        if (this == null || !gameObject.activeInHierarchy)
            return;

        await InitializeAsync();
    }

    public virtual void Awake() { }
    public virtual void Start()
    {
        Patrol = GetComponent<Patrol>();
        AILerp = GetComponent<AILerp>();
        Animator = GetComponentInChildren<Animator>();

        _ = InitializeAssets();

        if (TryGetComponent(out SphereCollider collider))
            collider.radius = Stats.AttackRange;
        if (AILerp == null) return;
        AILerp.speed = Stats.Speed * GameSettings.MovementSpeedMultiplier;
        AILerp.OnTargetReachedDelegate += EventOnTargetReached;
        AILerp.OnNewTargetPath += EventOnNewDestination;

     
    }

    public void ModifyStats(Entity bonusStat, float duration)
    {
        if (ModifiedStats) return;
        ModifiedStats = true;
        
        // Stop previous coroutine if it exists
        if (modifyStatsCoroutine != null)
            StopCoroutine(modifyStatsCoroutine);
            
        // Cache the new coroutine
        modifyStatsCoroutine = StartCoroutine(IEModifyStats(bonusStat, duration));
    }
    private IEnumerator IEModifyStats(Entity bonusStat, float duration)
    {
        float time = duration;

        ModifyEntity(bonusStat, true);
        while (time > 0)
        {
            time -= 1 * Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }
        ModifyEntity(bonusStat, false);
    }

    private void ModifyEntity(Entity statsToApply, bool apply)
    {
        if (Stats == null) return;
        Stats.Health += apply ? statsToApply.Health : -statsToApply.Health;
        Stats.Damage += apply ? statsToApply.Damage : -statsToApply.Damage;
        Stats.Speed += apply ? statsToApply.Speed : -statsToApply.Speed;
        Stats.AttackSpeed += apply ? -statsToApply.AttackSpeed : statsToApply.AttackSpeed;
        Stats.AttackRange += apply ? statsToApply.AttackRange : -statsToApply.AttackRange;
        ModifiedStats = apply;
    }

    public void SetStats(Entity stats) => Stats = stats;
    public void SetProjectile(Projectile projectile) => Projectile = projectile;
    public void AnimEventSetMove(bool state) => AILerp.canMove = state;
    public void SetPatrolPoint(Transform[] points) => Patrol.targets = points;
    public virtual IEnumerator IEAttackTarget() { yield return null; }
    public virtual void EventOnTargetReached()
    {
        if (Stats.HasDied) return;
        if (Stats.IsAttacking) return;
        PlayAnimator(CharacterAnimationState.Anim.Idle);
    }
    public virtual void EventOnNewDestination()
    {
        if (Stats.HasDied) return;
        if (Stats.IsAttacking) return;
        if (AILerp.isStopped) return;
        PlayAnimator(CharacterAnimationState.Anim.Walk);
    }

    public virtual IEnumerator IETargetPoolCheck()
    {
        while (true)
        {
            // Check for dead mobs
            TargetPool.RemoveAll(target => target.Stats.Health <= 0);
            Stats.IsAttacking = TargetPool.Count > 0;
            if (!Stats.IsAttacking)
                break;
            yield return new WaitForSeconds(3);
        }
        Stats.IsAttacking = false;
        DisableMovement(false);
        PlayAnimator(CharacterAnimationState.Anim.Idle);
    }

    public virtual void DisableMovement(bool state)
    {
        if (Patrol == null) return;
        if (AILerp == null) return;
        if (Stats.IsAttacking && !state) return;
        Stats.MovementStopped = !state;
        AILerp.canMove = !state;
        if (Stats.HasDied) return;
        PlayAnimator(state ? CharacterAnimationState.Anim.Idle : CharacterAnimationState.Anim.Walk);
    }
    public void PlayAnimator(CharacterAnimationState.Anim state)
    {
        if (Animator == null) return;
        Animator.Play(state.ToString());
        CurrentAnimationState = state;
    }
    public virtual void AttackTarget()
    {
        if (Stats.IsAttacking) return;
        
        if (Gate != null)
        {
            TargetPool = Gate.TargetPool;
            Stats.IsAttacking = true;
        }
        else
        {
            if (targetPoolCheckCoroutine != null)
                StopCoroutine(targetPoolCheckCoroutine);
                
            targetPoolCheckCoroutine = StartCoroutine(IETargetPoolCheck());
        }
        
        if (attackCoroutine != null)
            StopCoroutine(attackCoroutine);
            
        attackCoroutine = StartCoroutine(IEAttackTarget());
        PlayAnimator(CharacterAnimationState.Anim.Idle);
        DisableMovement(false);
    }
    public virtual void Die()
    {
        if (Stats.HasDied) return;
        Stats.IsAttacking = false;
        Stats.HasDied = true;
        if (SFXDie != null)
            SFXDie.Play();

        // Stop all cached coroutines
        if (attackCoroutine != null)
            StopCoroutine(attackCoroutine);
        if (targetPoolCheckCoroutine != null)
            StopCoroutine(targetPoolCheckCoroutine);
        if (modifyStatsCoroutine != null)
            StopCoroutine(modifyStatsCoroutine);
            
        if (TryGetComponent(out Rigidbody body))
            body.constraints = RigidbodyConstraints.None;
        AssetLoader.Instance.Release(SFXDie);

        AssetLoader.Instance.Release(gameObject,2);
    }
    public void ReleaseFromPool(Mob mob)
    {
        int index = TargetPool.IndexOf(mob);
        if (index == -1) return;
        TargetPool.RemoveAt(index);
    }
    public Mob PickTargetFromPool()
    {
        if (TargetPool.Count == 0) return null;

        // Remove any dead mobs before picking a target
        TargetPool.RemoveAll(target => target == null || target.Stats.Health <= 0);

        if (TargetPool.Count == 0) return null;

        int i = Random.Range(0, TargetPool.Count);
        if (TargetPool[i] != null && TargetPool[i].Stats.Health > 0)
            return TargetPool[i];
        return null;

    }

    public void ResetAttack() { }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Mob mob))
        {
            if (!TargetPool.Contains(mob))
                TargetPool.Add(mob);
            AttackTarget();
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out Mob mob))
        {
            if (TargetPool.Contains(mob))
                ReleaseFromPool(mob);
        }

    }
   
}
