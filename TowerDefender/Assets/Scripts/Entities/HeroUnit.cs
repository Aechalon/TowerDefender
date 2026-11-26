using System.Collections;
using System.Threading.Tasks;
using UnityEngine;

public class HeroUnit : BaseGateUnit
{
    [HideInInspector] public Hero.GateHero HeroType;
    public Projectile[] Projectiles { get; private set; }
    public SkillSphereAOE AOEProjectile { get; private set; }
    public int Retry { get; private set; }
    public float Cooldown { get; private set; }

    // Add these fields to cache coroutines
    private Coroutine activateSkillCoroutine;
    private Coroutine waitForActiveSkillCoroutine;
    private static readonly WaitForSeconds CooldownTick = new WaitForSeconds(1);
    private static readonly WaitForSeconds SkillRetryInterval = new WaitForSeconds(.5f);

    public override void Awake()
    {
        base.Awake();
        _ = InitializeAssets();
    }
    
    public void SetProjectile(params Projectile[] projectile) => Projectiles = projectile;
    public void SetAOE(SkillSphereAOE aoe) => AOEProjectile = aoe;

    public async Task InitializeAssets()
    {
        VFXRegen = (await AssetLoader.Instance.Spawn(GameResourcePath.VFXMeditatePPath, 
            transform.position + new Vector3(0,-.01f,0),
            transform.rotation,
            transform)).GetComponent<ParticleSystem>();
        VFXRegen.gameObject.SetActive(false);
        Cooldown = Stats.Cooldown / 2;
        Retry = 3;
        // Hidden while loading (moved or parked): ResetUnit starts the cooldown when it is shown
        if (isActiveAndEnabled)
            waitForActiveSkillCoroutine ??= StartCoroutine(WaitForActiveSkill());
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        activateSkillCoroutine = null;
        waitForActiveSkillCoroutine = null;
        if (Stats != null)
            Stats.OnRegen = false;
        if (VFXRegen != null)
            VFXRegen.Stop();
    }

    // Called after the hero is shown again at a gate; resumes a cooldown that was cut off
    public override void ResetUnit()
    {
        base.ResetUnit();
        if (VFXRegen != null && Cooldown > 0)
            waitForActiveSkillCoroutine ??= StartCoroutine(WaitForActiveSkill());
    }
    public override void AttackTarget()
    {
        
        // Get a target from the pool
        if (Gate != null)
            TargetPool = Gate.TargetPool;
        
        if (TargetPool.Count < 1) return;
        
        Mob mob = PickTargetFromPool();
        if (mob == null) return;
        
        // Set up the attack
        TargetMob = mob;
        ActivateSkill(mob);
        
        // Call base implementation to set IsAttacking and start IEAttackTarget
        base.AttackTarget();
    }
    public virtual void ActivateSkillType(){}

    public void ActivateSkill(Mob mob)
    {
        TargetMob = mob;
        
        // Only start the activation coroutine if we don't have one running
        activateSkillCoroutine ??= StartCoroutine(IEActivateSkill());
    }
    public void ActivateSkill()
    {
        if (TargetMob == null || TargetMob.Stats.Health <= 0)
            return;
        
        ActivateSkillType();
        Cooldown = Stats.Cooldown;
        Animator.Play(CharacterAnimationState.Hash(CharacterAnimationState.Anim.AttackA));
        
        // Start cooldown coroutine
        if (waitForActiveSkillCoroutine == null)
            waitForActiveSkillCoroutine = StartCoroutine(WaitForActiveSkill());
    }

    private IEnumerator WaitForActiveSkill()
    {
        if (Cooldown <= 0) 
        {
            waitForActiveSkillCoroutine = null;
            yield break;
        }
        
        VFXRegen.gameObject.SetActive(true);
        VFXRegen.Play();
        Stats.OnRegen = true;
        DisableMovement(true);
        PlayAnimator(CharacterAnimationState.Anim.Meditate);
        
        while (Cooldown > 0)
        {
            Cooldown -= 1;
            if (Cooldown == 0)
                break;
            yield return CooldownTick;
        }
        
        DisableMovement(false);
        PlayAnimator(CharacterAnimationState.Anim.Idle);
        Stats.OnRegen = false;
        if (VFXRegen != null) VFXRegen.Stop();
        // Clear the coroutine reference
        waitForActiveSkillCoroutine = null;
        
        // Check if we can attack again
        if (TargetPool.Count > 0)
            AttackTarget();
    }
    public IEnumerator IEActivateSkill()
    {
        if (TargetMob == null) 
        {
            activateSkillCoroutine = null;
            yield break;
        }
        
        while (TargetMob != null && TargetMob.gameObject.activeSelf)
        {
            // Only cast if we're not on cooldown
            if (Cooldown <= 0 && !Stats.OnRegen)
            {
                DisableMovement(false);
                Vector3 mobPosition = TargetMob.transform.position;
                transform.LookAt(mobPosition);
                transform.eulerAngles = new Vector3(0, transform.eulerAngles.y, 0);
                ActivateSkill();
            }
            yield return SkillRetryInterval;
        }
        TargetMob = null;
        activateSkillCoroutine = null;
    }
    public override void Die()
    {
        if (Stats.HasDied) return;
        if (VFXRegen != null) VFXRegen.Stop();
        Player.Instance.DeadHero[(int)HeroType] = true;
        PlayAnimator(CharacterAnimationState.Anim.Die);
        StopAllCoroutines();
        DisableMovement(false);
        base.Die();
    }




}
