using System.Collections;
using System.Threading.Tasks;
using UnityEngine;

public class Mob : MonoBehaviour
{
    #region HealthBar Variables
    public BaseHealthBar HealthBar;
    public Transform HealthBarTransform;
    #endregion

    [Header("Status")]

    public Entity Stats;

    public Vector3 AttackOffset;
    public Vector3 TargetOffset;
    public bool ModifiedStats { get; private set; }
    public Vector3 Destination => Movement.Destination;
    public MobMovement Movement { get; private set; }
    public Animator Animator { get; private set; }
    public Gate TargetGate { get; private set; }


    public CharacterAnimationState.Anim CurrentState {  get; private set; }
    private static readonly Vector3 DamageTextOffset = new Vector3(0, .5f, 0);


    protected Coroutine BlindIE;
    protected GateUnitEntity EnemyUnit;
    protected EnemyProjectile Projectile;
    protected EnemySpell Spell;
    protected BoxCollider Collider;
    protected AudioSource SFXDie;
    protected ParticleSystem VFXAttack;
    protected ParticleSystem VFXBuff;
    protected ParticleSystem VFXStun;

    protected Coroutine BlindCoroutine;
    protected Coroutine StunCoroutine;
    protected Coroutine StatsModifyCoroutine;
    protected Coroutine AttackLoopCoroutine;
    protected Coroutine TargetCheckerCoroutine;

    // The old Euler(0, -rotation.y, 0) fed a quaternion component in as degrees,
    // which was always within 1 degree of identity
    public Quaternion HealthBarConstantRotation => Quaternion.identity;
    private static readonly Vector3 StunVFXOffset = new Vector3(0, 1f, 0);
    private static readonly Vector3 BuffVFXOffset = new Vector3(0, .2f, 0);
    // Add coroutine cache field
    private Coroutine ReturnToPoolCoroutine;
    private Quaternion lastMobRotation;
    private WaitUntil _waitForAttackReset;
    private Vector3[] _route;
    private static bool _warnedNoRoute;
    private static readonly WaitForSeconds ReturnToPoolDelay = new WaitForSeconds(2f);

    // Shared by the attack loops so they don't allocate a WaitUntil per attack
    protected WaitUntil WaitForAttackReset => _waitForAttackReset ??= new WaitUntil(() => !Stats.Attacked);

    public void SetTargetGate(Gate gate) => TargetGate = gate;

    private async Task InitializeAssets()
    {

        AudioManager.Instance.AddSFX(SFXDie);

        // Damage numbers come from one pool shared by all mobs
        await DamageNumbers.Instance.Preload();

        // Most mobs are never stunned or buffed, so the VFX are created on first use
        await PrefabCache.Instance.Preload(GameResourcePath.VFXStunPPath);
        await PrefabCache.Instance.Preload(GameResourcePath.VFXBuffPPath);
    }

    private ParticleSystem GetStunVFX()
    {
        if (VFXStun == null)
            VFXStun = CreateVFX(GameResourcePath.VFXStunPPath, StunVFXOffset);
        return VFXStun;
    }

    private ParticleSystem GetBuffVFX()
    {
        if (VFXBuff == null)
            VFXBuff = CreateVFX(GameResourcePath.VFXBuffPPath, BuffVFXOffset);
        return VFXBuff;
    }

    private ParticleSystem CreateVFX(string path, Vector3 offset)
    {
        GameObject vfx = PrefabCache.Instance.Create(path, transform.position + offset, Quaternion.identity, transform);
        return vfx != null ? vfx.GetComponent<ParticleSystem>() : null;
    }

    public virtual void Awake()
    {
        Movement = GetComponent<MobMovement>();
        if (Movement == null)
            Movement = gameObject.AddComponent<MobMovement>();
        // Until AILerp is removed from the mob prefabs, keep it from moving the mob as well
        if (TryGetComponent(out Pathfinding.AILerp aiLerp))
            aiLerp.enabled = false;
        Animator = GetComponentInChildren<Animator>();
        Collider = GetComponent<BoxCollider>();

        // A collider without a Rigidbody is "static"; moving one every frame (MobMovement)
        // makes PhysX rebuild its static structures. A kinematic body makes it a cheap mover.
        if (!TryGetComponent(out Rigidbody body))
            body = gameObject.AddComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;
        body.interpolation = RigidbodyInterpolation.None;

        lastMobRotation = transform.rotation;

    }

    public void LateUpdate()
    {
        // Only update health bar rotation if mob has rotated
        if (HealthBarTransform != null && transform.rotation != lastMobRotation)
        {
            HealthBarTransform.rotation = HealthBarConstantRotation;
            lastMobRotation = transform.rotation;
        }
    }
    public void OnEnable()
    {
        SetupMob();
        DisableMovement(false);
        SetCollider(true);

    }
    private void OnDisable()
    {
        if (ReturnToPoolCoroutine != null)
        {
            StopCoroutine(ReturnToPoolCoroutine);
            ReturnToPoolCoroutine = null;
        }
        // Disabling stops every coroutine, so drop the stale handles
        AttackLoopCoroutine = null;
        TargetCheckerCoroutine = null;
    }
    public async virtual void Start()
    {
        await InitializeAssets();

    }
    // Per-wave stat growth, scaled by the level's Difficulty (1 = original growth)
    private void LevelIncreased(int level, float difficulty)
    {
        Stats.Health += Mathf.RoundToInt(Stats.Health * (level * .5f * difficulty));
        Stats.Damage += Mathf.RoundToInt(Stats.Damage * (level * .5f * difficulty));
        Stats.Speed += Mathf.RoundToInt(Stats.Speed * (level * .1f * difficulty));
    }

    public void PlayAnimator(CharacterAnimationState.Anim state)
    {
        int stateId = CharacterAnimationState.Hash(state);
        if (!Animator.HasState(0, stateId)) return;
        Animator.Play(stateId);
    }
    public void DisableMovement(bool enable)
    {
        bool preventMovement = Stats.IsStunned ||
            Stats.IsBlind ||
            Stats.IsWithinRange;

        if (!enable && preventMovement && TargetGate != null) return;
        Stats.MovementStopped = enable;
        Movement.CanMove = !enable;
        if (Stats.HasDied)
            return;
        PlayAnimator(Stats.MovementStopped ? CharacterAnimationState.Anim.Idle : CharacterAnimationState.Anim.Walk);
    }
    public void Stun(float seconds)
    {
        if (!gameObject.activeSelf) return;

        if (StunCoroutine != null)
        {
            StopCoroutine(StunCoroutine);
            if (VFXStun != null) VFXStun.Stop();
        }

        StunCoroutine = StartCoroutine(IEStunned(seconds));
    }

    // Picks one of the baked routes for this life; called by MobPool on spawn
    public void StartPath()
    {
        _route = MobPathManager.Instance != null ? MobPathManager.Instance.GetRandomPath() : null;
        if (_route == null)
        {
            if (!_warnedNoRoute)
                Debug.LogWarning("No baked mob paths (add MobPathManager to the A* Path object and press Generate Paths). Mobs will walk straight to the castle.");
            _warnedNoRoute = true;
            _route = new[] { Castle.Instance.transform.position };
        }
        FollowPath();
    }

    // Resumes the assigned route from the closest point on it
    public void FollowPath()
    {
        Movement.FollowRoute(_route);
        DisableMovement(false);
    }

    // Straight-line move to a single point, used while blinded
    public void SetDestination(Vector3 destination)
    {
        Movement.MoveTo(destination);
        DisableMovement(false);
    }
    public void TakeDamage(int damage, bool critical, float seconds)
    {
        StartCoroutine(IELateDamage(damage, critical, seconds));
    }
    private IEnumerator IELateDamage(int damage, bool critical, float seconds)
    {
        yield return WaitCache.Seconds(seconds);
        TakeDamage(damage, critical);
    }
    public void ModifyStats(Entity buff, float duration)
    {
        if (ModifiedStats) return;

        if (StatsModifyCoroutine != null)
        {
            StopCoroutine(StatsModifyCoroutine);
            if (VFXBuff != null) VFXBuff.Stop();
        }

        StatsModifyCoroutine = StartCoroutine(IEModifyStats(buff, duration));
    }

    private IEnumerator IEModifyStats(Entity buff, float duration)
    {
        try
        {
            ModifiedStats = true;
            if (GetBuffVFX() != null) VFXBuff.Play();
            ModifyEntity(buff, true);

            // Die() stops this coroutine, so no per-frame HasDied polling is needed
            yield return WaitCache.Seconds(duration);
        }
        finally
        {
            // Cleanup
            if (VFXBuff != null) VFXBuff.Stop();
            if (!Stats.HasDied)
            {
                ModifyEntity(buff, false);
            }
            ModifiedStats = false;
            StatsModifyCoroutine = null;
        }
    }
    private void ModifyEntity(Entity buff, bool apply)
    {
        int healthDelta = apply ? buff.Health : -buff.Health;
        Stats.Health += healthDelta;
        Stats.Damage += apply ? buff.Damage : -buff.Damage;
        Stats.Speed += apply ? buff.Speed : -buff.Speed;
        Stats.AttackSpeed += apply ? -buff.AttackSpeed : buff.AttackSpeed ;
        Stats.AttackRange += apply ? buff.AttackRange : -buff.AttackRange;
        ModifiedStats = apply;
        ApplyModifiedStats(healthDelta);
    }

    // Only pushes changed stats to movement and the health bar; a full MobSetUp
    // would reset combat state, refill health and re-apply level scaling
    private void ApplyModifiedStats(int healthDelta)
    {
        Movement.Speed = Stats.Speed;
        Animator.speed = Stats.Speed;

        if (HealthBar == null || HealthBar.HealthSystem == null) return;
        int maxHealth = Mathf.Max(1, HealthBar.MaxHealth + healthDelta);
        Stats.Health = Mathf.Clamp(Stats.Health, 1, maxHealth);
        HealthBar.SetMaxHealth(maxHealth);
        HealthBar.SetHealth(Stats.Health);
    }

    public void TakeDamage(int damage, bool critical)
    {
        if (Stats.HasDied) return;
        if (HealthBar == null) return;
        HealthBar.TakeDamage(damage);
        DamageNumbers.Instance.Show(transform.position + DamageTextOffset, transform.lossyScale, damage, critical);
        Stats.Health = HealthBar.GetHealth();

        if (Stats.Health > 0)
        {
            // Disable Hit Animation
            // PlayAnimator(CharacterAnimationState.Anim.Hit);
            return;
        }
        Die();
    }
    public void AttackTarget(Gate gate)
    {
        if (Stats.IsAttacking && TargetGate == gate) return;

        if (AttackLoopCoroutine != null)
            StopCoroutine(AttackLoopCoroutine);
        AttackLoopCoroutine = StartCoroutine(IEAttackTarget(gate));
    }

    public virtual IEnumerator IEAttackTarget(Gate gate) { yield return null; }

    protected void StartTargetChecker(Transform target, float interval)
    {
        if (TargetCheckerCoroutine != null)
            StopCoroutine(TargetCheckerCoroutine);
        TargetCheckerCoroutine = StartCoroutine(IETargetChecker(target, interval));
    }

    public IEnumerator IETargetChecker(Transform target, float interval)
    {
        if(TargetGate != null)
            transform.LookAt(TargetGate.transform.position);
        WaitForSeconds checkInterval = new WaitForSeconds(interval);
        bool wasWithinRange = false;

        while (Stats.IsAttacking)
        {
            if(TargetGate == null || TargetGate.Health <= 0)
                break;
            float sqrDistance = (transform.position - target.position).sqrMagnitude;
            bool currentlyWithinRange = sqrDistance <= Stats.AttackRange * Stats.AttackRange;

            if (currentlyWithinRange != wasWithinRange)
            {
                DisableMovement(currentlyWithinRange);
                wasWithinRange = currentlyWithinRange;
            }

            Stats.IsWithinRange = currentlyWithinRange;
            yield return checkInterval;
        }
        ContinueDestination();
    }
    public void ContinueDestination()
    {
        // Called from the end of either loop; stop the other one so it can't
        // later reset a newer target or path again
        if (TargetCheckerCoroutine != null)
        {
            StopCoroutine(TargetCheckerCoroutine);
            TargetCheckerCoroutine = null;
        }
        if (AttackLoopCoroutine != null)
        {
            StopCoroutine(AttackLoopCoroutine);
            AttackLoopCoroutine = null;
        }
        TargetGate = null;
        FollowPath();
        PlayAnimator(CharacterAnimationState.Anim.Walk);
        Stats.Attacked = false;
        Stats.IsWithinRange = false;
        Stats.IsAttacking = false;
    }
    public void AttackReset()
    {
        Stats.Attacked = false;
        Stats.OnTaunt = false;
    }
    public virtual void PerformTaunt()
    {
        if (Stats.OnTaunt) return;
        Stats.OnTaunt = true;
    }
    public virtual void Attack(bool withinRange){}

    public virtual void SetupMob(){
        MobSetUp();
    }

    private void MobSetUp()
    {
        Movement.Speed = Stats.Speed;
        Animator.speed = Stats.Speed;
        Stats.Refresh();
        Stats.Level = LevelSpawner.Instance.TotalWaves <= 0 ? 1 : LevelSpawner.Instance.TotalWaves;
        if (Stats.Type != MobType.Boss)
            LevelIncreased(Stats.Level, LevelSpawner.Instance.CurrentLevel.Difficulty);
        // After level scaling so recycled mobs get the same scaled health as new ones
        _ = SpawnHealthBar();

    }
    public async Task SpawnHealthBar()
    {
        if (HealthBar == null)
        {
            Transform healthBarTransform = (await AssetLoader.Instance.Spawn(GameResourcePath.HealthBarPPath,
                transform.position + GameSettings.MobHealthBarPositionOffset, HealthBarConstantRotation,
                transform)).transform;
            HealthBarTransform = healthBarTransform;
            HealthBarTransform.localScale = GameSettings.MobHealthBarScale;
            HealthBar = HealthBarTransform.GetComponent<BaseHealthBar>();
            HealthBar.SetParent(transform);
            HealthBar.Setup(Stats.Health, HealthBarTransform);
            HealthBar.gameObject.SetActive(false);
        }
        else
        {
            HealthBar.gameObject.SetActive(true);
            HealthBar.Setup(Stats.Health, HealthBarTransform);
            HealthBar.SetHealth(Stats.Health);
            HealthBar.SetMaxHealth(Stats.Health);
        }
    }

    public void SetCollider(bool state)
    {
        DisableMovement(!state);
        Collider.enabled = state;

    }
    public virtual void Die()
    {
        if (Stats.HasDied) return;
        if(SFXDie.clip != null)
        SFXDie.Play();

        // Reset references
        Stats.HasDied = true;
        BlindCoroutine = null;
        StunCoroutine = null;
        StatsModifyCoroutine = null;
        AttackLoopCoroutine = null;
        TargetCheckerCoroutine = null;

        // StopAllCoroutines skips their finally blocks, so clear what they would have
        StopAllCoroutines();
        ModifiedStats = false;
        if (VFXBuff != null) VFXBuff.Stop();
        if (VFXStun != null) VFXStun.Stop();

        DisableMovement(true);
        PlayAnimator(CharacterAnimationState.Anim.Die);

        LevelManager.Instance.MobKilled(Stats.Type);

        if (HealthBar.Die())
            ReturnToPool();

    }
    public void ReturnToPool()
    {
        if (ReturnToPoolCoroutine != null)
        {
            StopCoroutine(ReturnToPoolCoroutine);
            ReturnToPoolCoroutine = null;
        }

        if (!gameObject.activeSelf) return;
        ReturnToPoolCoroutine = StartCoroutine(IEReturnToPool());

    }

    public void Blind(Vector3[] destination, float duration)
    {
        if (Stats.IsBlind) return;

        // Stop existing blind coroutine if it exists
        if (BlindCoroutine != null)
        {
            StopCoroutine(BlindCoroutine);
            if (VFXStun != null) VFXStun.Stop();
        }

        BlindCoroutine = StartCoroutine(IEBlind(destination, duration));
    }
    // Blind targets are random offsets that include height; stay on the mob's own level
    private Vector3 PickBlindPoint(Vector3[] randomDestination)
    {
        Vector3 point = randomDestination[Random.Range(0, randomDestination.Length)];
        point.y = transform.position.y;
        return point;
    }

    private IEnumerator IEBlind(Vector3[] randomDestination, float duration)
    {
        try
        {
            Stats.IsBlind = true;
            Vector3 currentDestination = PickBlindPoint(randomDestination);

            SetDestination(currentDestination);
            if (GetStunVFX() != null) VFXStun.Play();
            float time = 0;

            while (time <= duration && !Stats.HasDied)
            {
                time += Time.deltaTime;

                if ((transform.position - currentDestination).sqrMagnitude <= 1)
                {
                    currentDestination = PickBlindPoint(randomDestination);
                    SetDestination(currentDestination);
                }

                yield return null;
            }
        }
        finally
        {
            // Cleanup
            Stats.IsBlind = false;
            if (!Stats.HasDied)
            {
                FollowPath();
            }
            if (VFXStun != null) VFXStun.Stop();
            BlindCoroutine = null;
        }
    }


    private IEnumerator IEStunned(float seconds)
    {
        try
        {
            DisableMovement(true);
            if (GetStunVFX() != null) VFXStun.Play();
            Stats.IsStunned = true;
            PlayAnimator(CharacterAnimationState.Anim.Stunned);

            // Die() stops this coroutine, so no per-frame HasDied polling is needed
            yield return WaitCache.Seconds(seconds);
        }
        finally
        {
            // Cleanup
            Stats.IsStunned = false;
            if (!Stats.HasDied)
            {
                DisableMovement(false);
            }
            if (VFXStun != null) VFXStun.Stop();
            StunCoroutine = null;
        }
    }

    private IEnumerator IEReturnToPool()
    {
        try
        {
            yield return ReturnToPoolDelay;

            if (gameObject.activeSelf) // Double check active state
            {
                Stats.HasDied = false;
                MobPool.Instance.ReturnMob(this);
                if (HealthBar != null)
                {
                    HealthBar.gameObject.SetActive(false);
                }
            }
        }
        finally
        {
            ReturnToPoolCoroutine = null;
        }
    }



    public enum MobType
    {
        Swordsman,
        Archer,
        Tank,
        Wizard,
        Boss,
    }
}

