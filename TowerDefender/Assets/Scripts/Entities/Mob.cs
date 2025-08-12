using Pathfinding;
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
    public Vector3 Destination { get; private set; }
    public AILerp AILerp { get; private set; }
    public Animator Animator { get; private set; }
    public Gate TargetGate { get; private set; }
 

    public CharacterAnimationState.Anim CurrentState {  get; private set; }
    public FloatingTextObjectPool DamageTextPool { get; private set; }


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

    public Quaternion HealthBarConstantRotation { get; private set; }
    // Add coroutine cache field
    private Coroutine ReturnToPoolCoroutine;
    private Quaternion lastMobRotation;

    public void SetTargetGate(Gate gate) => TargetGate = gate;

    private async Task InitializeAssets()
    {

        AudioManager.Instance.AddSFX(SFXDie);

        GameObject textPoolObj = await AssetLoader.Instance.Spawn(GameResourcePath.FloatingTextPoolPath,
            transform.position + new Vector3(0, .5f, 0), Quaternion.identity,
            parent: transform);

        GameObject vfxStun = await AssetLoader.Instance.Spawn(GameResourcePath.VFXStunPPath,
            transform.position + new Vector3(0, 1f, 0), Quaternion.identity,
            parent: transform);

        GameObject vfxBuff = await AssetLoader.Instance.Spawn(GameResourcePath.VFXBuffPPath,
            transform.position + new Vector3(0, .2f, 0), Quaternion.identity,
            parent: transform);

        DamageTextPool = textPoolObj.GetComponent<FloatingTextObjectPool>();
        VFXStun = vfxStun.GetComponent<ParticleSystem>();
        VFXBuff = vfxBuff.GetComponent<ParticleSystem>();
    }

    public virtual void Awake()
    {
        AILerp = GetComponent<AILerp>();
        Animator = GetComponentInChildren<Animator>();
        Collider = GetComponent<BoxCollider>();
  
        HealthBarConstantRotation = Quaternion.Euler(0, -transform.rotation.y, 0);
        lastMobRotation = transform.rotation;

    }

    public void LateUpdate()
    {
        // Only update health bar rotation if mob has rotated
        if (transform.rotation != lastMobRotation)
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
    }
    public async virtual void Start()
    {
        await InitializeAssets();
    
    }
    private void LevelIncreased(int level)
    {
        Stats.Health += Mathf.RoundToInt(Stats.Health * (level * .5f));
        Stats.Damage += Mathf.RoundToInt(Stats.Damage * (level * .5f));
        Stats.Speed += Mathf.RoundToInt(Stats.Speed * (level * .1f));
    }

    public void PlayAnimator(CharacterAnimationState.Anim state)
    {
        var stateId = Animator.StringToHash(state.ToString());
        var hasState = Animator.HasState(0, stateId);
        if (!hasState) return;
        Animator.Play(state.ToString());
    }
    public void DisableMovement(bool enable)
    {
        bool preventMovement = Stats.IsStunned || 
            Stats.IsBlind ||
            Stats.IsWithinRange;
       
        if (!enable && preventMovement && TargetGate != null) return;
        Stats.MovementStopped = enable;
        AILerp.canMove = !enable;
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
            VFXStun.Stop();
        }

        StunCoroutine = StartCoroutine(IEStunned(seconds));
    }

    public void SetDestination(Vector3 destination)
    {
        Destination = destination;
        AILerp.destination = destination;
        AILerp.SearchPath();
        DisableMovement(false);
    }
    public void TakeDamage(int damage, bool critical, float seconds)
    {
        StartCoroutine(IELateDamage(damage, critical, seconds));
    }
    private IEnumerator IELateDamage(int damage, bool critical, float seconds)
    {
        yield return new WaitForSeconds(seconds);
        TakeDamage(damage, critical);
    }
    public void ModifyStats(Entity buff, float duration)
    {
        if (ModifiedStats) return;

        if (StatsModifyCoroutine != null)
        {
            StopCoroutine(StatsModifyCoroutine);
            VFXBuff.Stop();
        }

        StatsModifyCoroutine = StartCoroutine(IEModifyStats(buff, duration));
    }

    private IEnumerator IEModifyStats(Entity buff, float duration)
    {
        try
        {
            ModifiedStats = true;
            VFXBuff.Play();
            ModifyEntity(buff, true);

            float time = duration;
            while (time > 0 && !Stats.HasDied)
            {
                time -= Time.deltaTime;
                yield return null;
            }
        }
        finally
        {
            // Cleanup
            VFXBuff.Stop();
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
        Stats.Health += apply ?  buff.Health : -buff.Health;
        Stats.Damage += apply ? buff.Damage : -buff.Damage;
        Stats.Speed += apply ? buff.Speed : -buff.Speed;
        Stats.AttackSpeed += apply ? -buff.AttackSpeed : buff.AttackSpeed ;
        Stats.AttackRange += apply ? buff.AttackRange : -buff.AttackRange;
        ModifiedStats = apply;
        MobSetUp();
    }

    public void TakeDamage(int damage, bool critical)
    {
        if (Stats.HasDied) return;
        HealthBar.TakeDamage(damage);
        if (DamageTextPool != null)
            DamageTextPool.DamageTaken(damage, critical);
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
        StartCoroutine(IEAttackTarget(gate));
    }

    public virtual IEnumerator IEAttackTarget(Gate gate) { yield return null; }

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
            float distance = Vector3.Distance(transform.position, target.position);
            bool currentlyWithinRange = distance <= Stats.AttackRange;
            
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
        StopCoroutine(IETargetChecker(Castle.Instance.transform,1f));
        StopCoroutine(IEAttackTarget(null));
        TargetGate = null;
        SetDestination(Castle.Instance.transform.position);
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
        AILerp.speed = Stats.Speed;
        Animator.speed = Stats.Speed;
        Stats.Refresh();
        _ = SpawnHealthBar();
        Stats.Level = LevelSpawner.Instance.TotalWaves <= 0 ? 1 : LevelSpawner.Instance.TotalWaves;
        if (Stats.Type != MobType.Boss)
            LevelIncreased(Stats.Level);

    }
    public async Task SpawnHealthBar()
    {
        if (HealthBar == null)
        {
            Transform healthBarTransform = (await AssetLoader.Instance.Spawn(GameResourcePath.HealthBarPPath,
                transform.position + GameSettings.MobHealthBarPositionOffset, Quaternion.Euler(0, 180, 0),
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
        // Stop all active coroutines
        if (BlindCoroutine != null) StopCoroutine(BlindCoroutine);
        if (StunCoroutine != null) StopCoroutine(StunCoroutine);
        if (StatsModifyCoroutine != null) StopCoroutine(StatsModifyCoroutine);

        // Reset references
        Stats.HasDied = true;
        BlindCoroutine = null;
        StunCoroutine = null;
        StatsModifyCoroutine = null;

        // Continue with normal die logic
        StopAllCoroutines();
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
            VFXStun.Stop();
        }

        BlindCoroutine = StartCoroutine(IEBlind(destination, duration));
    }
    private IEnumerator IEBlind(Vector3[] randomDestination, float duration)
    {
        try
        {
            Stats.IsBlind = true;
            Vector3 originalDestination = Castle.Instance.transform.position;
            Vector3 currentDestination = randomDestination[Random.Range(0, randomDestination.Length - 1)];

            SetDestination(currentDestination);
            VFXStun.Play();
            float time = 0;

            while (time <= duration && !Stats.HasDied)
            {
                time += Time.deltaTime;
                
                if (Vector3.Distance(transform.position, currentDestination) <= 1)
                {
                    currentDestination = randomDestination[Random.Range(0, randomDestination.Length-1)];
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
                SetDestination(Castle.Instance.transform.position);
            }
            VFXStun.Stop();
            BlindCoroutine = null;
        }
    }


    private IEnumerator IEStunned(float seconds)
    {
        try
        {
            DisableMovement(true);
            VFXStun.Play();
            Stats.IsStunned = true;
            PlayAnimator(CharacterAnimationState.Anim.Stunned);
            
            float time = 0;
            while (time < seconds && !Stats.HasDied)
            {
                time += Time.deltaTime;
                yield return null;
            }
        }
        finally
        {
            // Cleanup
            Stats.IsStunned = false;
            if (!Stats.HasDied)
            {
                DisableMovement(false);
            }
            VFXStun.Stop();
            StunCoroutine = null;
        }
    }

    private IEnumerator IEReturnToPool()
    {
        try
        {
            yield return new WaitForSeconds(2f);
            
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

