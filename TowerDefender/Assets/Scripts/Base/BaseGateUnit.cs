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
    protected AudioSource SFXShoot;
    protected AudioSource SFXDie;
    protected ParticleSystem VFXRegen;
    protected GameObject VFXShoot;
    protected AILerp AILerp;
    protected Patrol Patrol;
    // Wall-mount units walk their checkpoints without A*; heroes still use Patrol + AILerp
    protected CheckpointPatrol CheckpointPatrol;
    protected Animator Animator;

    // Add these fields to cache coroutines
    protected Coroutine attackCoroutine;
    protected Coroutine targetPoolCheckCoroutine;
    protected Coroutine modifyStatsCoroutine;

    // Floor for upgraded attack intervals; at 0 a WaitForSeconds resumes every frame
    public const float MinAttackInterval = .1f;
    private static readonly WaitForSeconds TargetPoolCheckInterval = new WaitForSeconds(3);

    private SphereCollider _rangeCollider;

    #region Pooling
    // Set by GateUnitPool: when true, death hides the unit for reuse instead of destroying it
    public bool Pooled { get; internal set; }
    public bool InPool { get; internal set; }
    public string PoolKey { get; internal set; }
    public Vector3 SpawnScale { get; internal set; }
    public Gate AssignedGate => Gate;

    private static readonly WaitForSeconds DeathAnimationDelay = new WaitForSeconds(2);
    private Entity _appliedBonus;
    private RigidbodyConstraints? _savedConstraints;
    #endregion

    public void SetGate(Gate gate)
    {
        Gate = gate;
        // Share the gate's pool from the start; mobs added to a private list
        // before the first AttackTarget used to be lost when it swapped lists
        if (gate != null)
            TargetPool = gate.TargetPool;
    }

    // Matches the trigger sphere, including any scale on the unit
    public bool IsInRange(Vector3 position)
    {
        if (_rangeCollider == null)
            return (transform.position - position).sqrMagnitude <= Stats.AttackRange * Stats.AttackRange;

        Vector3 scale = _rangeCollider.transform.lossyScale;
        float radius = _rangeCollider.radius * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z));
        Vector3 center = _rangeCollider.transform.TransformPoint(_rangeCollider.center);
        return (center - position).sqrMagnitude <= radius * radius;
    }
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

        if (TryGetComponent(out _rangeCollider))
            _rangeCollider.radius = Stats.AttackRange;
        // Trigger events need a Rigidbody on one side. Only units with a range trigger (wall mounts)
        // need one; gate archers, cannons and heroes take targets from the Gate's pool instead.
        // Kinematic so physics doesn't move them.
        if (_rangeCollider != null && GetComponentInParent<Rigidbody>() == null)
        {
            Rigidbody body = gameObject.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
        }
        if (TryGetComponent(out CheckpointPatrol checkpoint))
            UseCheckpointPatrol(checkpoint);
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
        ModifyEntity(bonusStat, true);
        _appliedBonus = bonusStat;
        yield return WaitCache.Seconds(duration);
        _appliedBonus = null;
        ModifyEntity(bonusStat, false);
        modifyStatsCoroutine = null;
    }

    // Hiding the unit stops its coroutines; drop their handles and undo a running buff
    // so it comes back clean when shown again
    protected virtual void OnDisable()
    {
        attackCoroutine = null;
        targetPoolCheckCoroutine = null;
        modifyStatsCoroutine = null;
        if (_appliedBonus != null)
        {
            ModifyEntity(_appliedBonus, false);
            _appliedBonus = null;
        }
        ModifiedStats = false;
        if (Stats != null)
            Stats.IsAttacking = false;
    }

    // Brings a pooled unit back to a fresh, alive state. Call once it is active again.
    public virtual void ResetUnit()
    {
        InPool = false;
        TargetMob = null;
        if (Stats != null)
        {
            Stats.HasDied = false;
            Stats.IsAttacking = false;
            Stats.MovementStopped = false;
        }
        if (_savedConstraints.HasValue && TryGetComponent(out Rigidbody body))
        {
            body.constraints = _savedConstraints.Value;
            _savedConstraints = null;
        }
        SetCanMove(true);
        PlayAnimator(CharacterAnimationState.Anim.Idle);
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
    public void AnimEventSetMove(bool state) => SetCanMove(state);

    // Called by WallMount right after spawning, possibly before Start
    public void SetPatrolPoint(Transform[] points)
    {
        if (TryGetComponent(out Patrol patrol))
        {
            patrol.targets = points;
            return;
        }

        if (!TryGetComponent(out CheckpointPatrol checkpoint))
            checkpoint = gameObject.AddComponent<CheckpointPatrol>();
        UseCheckpointPatrol(checkpoint);
        checkpoint.SetCheckpoints(points);
    }

    private void UseCheckpointPatrol(CheckpointPatrol checkpoint)
    {
        if (CheckpointPatrol == checkpoint) return;
        CheckpointPatrol = checkpoint;
        CheckpointPatrol.Speed = Stats.Speed * GameSettings.MovementSpeedMultiplier;
        CheckpointPatrol.OnTargetReached += EventOnTargetReached;
        CheckpointPatrol.OnNewTarget += EventOnNewDestination;
    }

    private void SetCanMove(bool canMove)
    {
        if (CheckpointPatrol != null) CheckpointPatrol.CanMove = canMove;
        if (AILerp != null) AILerp.canMove = canMove;
    }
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
        if (AILerp != null && AILerp.isStopped) return;
        if (CheckpointPatrol != null && !CheckpointPatrol.CanMove) return;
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
            yield return TargetPoolCheckInterval;
        }
        Stats.IsAttacking = false;
        DisableMovement(false);
        PlayAnimator(CharacterAnimationState.Anim.Idle);
    }

    public virtual void DisableMovement(bool state)
    {
        bool hasAStarPatrol = Patrol != null && AILerp != null;
        if (CheckpointPatrol == null && !hasAStarPatrol) return;
        if (Stats.IsAttacking && !state) return;
        Stats.MovementStopped = !state;
        SetCanMove(!state);
        if (Stats.HasDied) return;
        // A checkpoint unit resuming mid-wait stands still until its delay ends
        bool idle = state || (CheckpointPatrol != null && CheckpointPatrol.IsWaiting);
        PlayAnimator(idle ? CharacterAnimationState.Anim.Idle : CharacterAnimationState.Anim.Walk);
    }
    public void PlayAnimator(CharacterAnimationState.Anim state)
    {
        if (Animator == null) return;
        Animator.Play(CharacterAnimationState.Hash(state));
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
        {
            _savedConstraints ??= body.constraints;
            body.constraints = RigidbodyConstraints.None;
        }

        // Pooled units are hidden after the death animation and reused by the next spawn
        if (Pooled)
        {
            StartCoroutine(IEReturnToPool());
            return;
        }

        // Release the clip handle AddSound took, once the death sound has had time to play
        if (SFXDie != null)
            AssetLoader.Instance.Release(SFXDie.clip, 2);

        AssetLoader.Instance.Release(gameObject,2);
    }

    private IEnumerator IEReturnToPool()
    {
        yield return DeathAnimationDelay;
        GateUnitPool.Instance.Return(this);
    }

    // Dozens of units firing the same clip in one frame cost a lot on WebGL and sound like one
    private static readonly Dictionary<AudioClip, float> _lastClipPlayTime = new Dictionary<AudioClip, float>();
    private const float MinClipInterval = .08f;

    protected static void PlayShared(AudioSource source)
    {
        if (source == null || source.clip == null) return;
        float now = Time.time;
        // now < last: Time.time restarted with a new scene
        if (_lastClipPlayTime.TryGetValue(source.clip, out float last) && now >= last && now - last < MinClipInterval)
            return;
        _lastClipPlayTime[source.clip] = now;
        source.Play();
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

    // Target for the next shot. Units on a gate with UnitsPickOwnTarget keep their current
    // target while it is valid, otherwise take the closest reachable enemy on the gate's list.
    // Everyone else (mode off, or wall-mount units with no gate) picks at random.
    protected Mob AcquireTarget()
    {
        if (Gate == null || !Gate.UnitsPickOwnTarget)
            return PickTargetFromPool();

        if (IsValidTarget(TargetMob))
            return TargetMob;

        TargetPool.RemoveAll(target => target == null || target.Stats.Health <= 0);

        Mob closest = null;
        float closestSqr = float.MaxValue;
        Vector3 position = transform.position;
        foreach (Mob mob in TargetPool)
        {
            if (!mob.gameObject.activeSelf || !IsInRange(mob.transform.position)) continue;
            float sqr = (mob.transform.position - position).sqrMagnitude;
            if (sqr >= closestSqr) continue;
            closestSqr = sqr;
            closest = mob;
        }
        return closest;
    }

    private bool IsValidTarget(Mob mob) =>
        mob != null
        && mob.gameObject.activeSelf
        && mob.Stats.Health > 0
        && TargetPool.Contains(mob)
        && IsInRange(mob.transform.position);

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
        if (!other.TryGetComponent(out Mob mob)) return;

        // The pool is shared by every unit on the gate, so leaving this unit's
        // range alone must not drop a mob the others can still reach
        if (Gate != null)
            Gate.ReleaseIfOutOfRange(mob);
        else
            ReleaseFromPool(mob);

    }
   
}
