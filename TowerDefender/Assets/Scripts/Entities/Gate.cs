using UnityEngine;
using System.Collections.Generic;
using Pathfinding; 
using System.Collections;
using System.Threading.Tasks;

public class Gate : MonoBehaviour
{
    [Header("Variables")]
    #region HealthBar Variables
    public int Health;
    public int MaxHealth;
    public BaseHealthBar HealthBar {  get; private set; }
    public Transform HealthBarTransform{ get; private set; }
    #endregion

    public int GateID;
    public bool IsLargeGate;
    public int CurrentMesh {  get; private set; }
    public int AddedHeroHealth { get; private set; }
    public int DamageTaken { get; private set; }
    public int LevelCheckpoint {  get; private set; }
    public bool IsDead {  get; private set; }

    public Entity Stats;
    public ParticleSystem VFXGateDestruction {  get; private set; }
    public HeroUnit HeroUnit { get; private set; }
    public CannonUnit[] Cannon { get; private set; }
    public ArcherUnit[] Archer { get; private set; }

    public MeshFilter GateMeshFilter { get; private set; }
    public Transform[] FlagTransform { get; private set; }
    public GateCollider GateCollider { get; private set; }
    public List<Mob> TargetPool { get; private set; }
    public AudioSource SFXDie { get; private set; }

    [Header("Targeting")]
    [Tooltip("On: each archer and cannon picks its own target from this gate's enemy list " +
             "(the closest one it can reach) and stays on it until it dies or leaves the list.\n" +
             "Off: every shot picks a random enemy from the list.")]
    [SerializeField] private bool _unitsPickOwnTarget = true;
    public bool UnitsPickOwnTarget => _unitsPickOwnTarget;

    // Assigned in the prefab so the gate does not depend on child order
    [Header("References")]
    [SerializeField] private MeshFilter _meshFilter;
    [SerializeField] private Transform _heroPatrolRoot;
    [SerializeField] private Transform _archerPlatform;
    [SerializeField] private Transform _flagParent;
    [Tooltip("One per cannon slot. Cannons are parented here, so the point's scale sets the cannon's size")]
    [SerializeField] private Transform[] _cannonPoints;
    [Tooltip("Collider the player clicks to open the gate panel")]
    [SerializeField] private Collider _bodyCollider;

    private Coroutine targetPoolCheckCoroutine;
    private static readonly WaitForSeconds EmptyPoolCheckInterval = new WaitForSeconds(1f);
    private static readonly WaitForSeconds PoolCheckInterval = new WaitForSeconds(3f);

    private void Awake()
    {
        TargetPool = new List<Mob>();
        GateMeshFilter = _meshFilter;
        FlagTransform = new Transform[_flagParent.childCount];
        for (int i = 0; i < _flagParent.childCount; i++)
            FlagTransform[i] = _flagParent.GetChild(i);
    }

    private async void Start()
    {
        GateCollider = (await AssetLoader.Instance.Spawn(GameResourcePath.GateColliderPPath, transform.position))
            .GetComponent<GateCollider>();
        SFXDie = (await AssetLoader.Instance.AddSound(gameObject, GameResourcePath.SFXTankDiePath, false));
        AudioManager.Instance.AddSFX(SFXDie);
        _ = RetrieveGateData();
        GateSetUp();
        GateCollider.SetOwner(this);
    }

    private async Task RetrieveGateData()
    {
        Transform healthBarTransform = (await AssetLoader.Instance.Spawn(GameResourcePath.HealthBarPPath,
            new Vector3(0,-10,0),
            Quaternion.identity, null)).transform;
        healthBarTransform.localScale =  GameSettings.GateHealthBarScale;
        healthBarTransform.transform.position = 
            transform.position + (IsLargeGate ? GameSettings.LargeGateHealthBarPositionOffset : GameSettings.SmallGateHealthBarPositionOffset);
        HealthBarTransform = healthBarTransform;
        HealthBar = healthBarTransform.GetComponent<BaseHealthBar>().Setup(Player.Instance.PlayerUnit[GateID].GateHealth,
            HealthBarTransform);

        Player.Instance.Gate[GateID] = this;
        Player.Instance.PlayerUnit[GateID].GateID = GateID;
        GateUnitEntity currentGateUnit = Player.Instance.PlayerUnit[GateID];

        currentGateUnit.MaxArchers = (IsLargeGate ? LargeGate.AllowedArchers : SmallGate.AllowedArchers) * currentGateUnit.GateLevel;
        currentGateUnit.MaxCannons = (IsLargeGate ? LargeGate.AllowedCannons : SmallGate.AllowedCannons) * currentGateUnit.GateLevel;
      
        Archer = new ArcherUnit[currentGateUnit.MaxArchers];
        Cannon = new CannonUnit[currentGateUnit.MaxCannons];

        int gateHealth = currentGateUnit.GateHealth;
        Health = gateHealth;
        MaxHealth = currentGateUnit.GateMaxHealth;
        HealthBar.SetHealth(Health);
        HealthBar.SetMaxHealth(MaxHealth);
        VFXGateDestruction = (await AssetLoader.Instance.Spawn(GameResourcePath.VFXGateDestructionPPath,
            transform.position, transform.rotation))
            .GetComponent<ParticleSystem>();
        VFXGateDestruction.gameObject.SetActive(false);
        UpdateGateFlag();
        SwapMesh();
    }
    public void GateSetUp()
    {
        _ = SpawnCannon();
        _ = SpawnArcher();
        _ = SpawnHero();
    }
    public void UpdateGateFlag()
    {
        GateUnitEntity currentUnit = Player.Instance.PlayerUnit[GateID];
        int amountOfFlag = Mathf.RoundToInt(currentUnit.GateLevel /  GameSettings.FlagTargetLevel.Length);
        amountOfFlag += 1;
        LevelCheckpoint = currentUnit.GateLevel %  GameSettings.FlagTargetLevel.Length * amountOfFlag;
        int remainder = 
            Mathf.RoundToInt(currentUnit.GateLevel %  GameSettings.FlagTargetLevel.Length);
        remainder = remainder == 0 ? 1 : remainder;

        for (int i = 0; i < amountOfFlag; i++)
        {
            if (i > FlagTransform.Length - 1) continue;
            if (LevelCheckpoint != 0)
                FlagTransform[i].gameObject.SetActive(true);
        }

       for (int i = 0; i < amountOfFlag; i++)
       {
            if (i == 0) continue;
            if (i > FlagTransform.Length) break;

            FlagTransform[i - 1]
           .GetComponent<Flag>()
           .FlagSkin.material.color
           = LevelColorManager.Instance.GetFlagLevelColor( GameSettings.FlagTargetLevel.Length);
       }
       if (amountOfFlag > FlagTransform.Length) return;

        if (!FlagTransform[amountOfFlag-1].gameObject.activeSelf) return;
        FlagTransform[amountOfFlag-1]
            .GetComponent<Flag>()
            .FlagSkin.material.color
            = LevelColorManager.Instance.GetFlagLevelColor(remainder);
    }
    public async void CheckGateHero()
    {
        if (IsDead) return;

        Hero.GateHero wanted = Player.Instance.PlayerUnit[GateID].GateHero;
        if (HeroUnit != null && HeroUnit.HeroType == wanted) return;

        // Hide the current hero for later reuse; SpawnHero brings in (or moves over) the wanted one
        DestroyHero();
        if (wanted != Hero.GateHero.Empty)
            await SpawnHero();
    }

    // Takes the hero off this gate and hides it. It is not destroyed: assigning it again
    // to any gate shows the same instance.
    public void DestroyHero()
    {
        HeroUnit hero = HeroUnit;
        if (hero == null) return;
        DetachHero(hero);
        hero.SetGate(null);
        GateUnitPool.Instance.Return(hero);
    }

    // Clears this gate's link to the hero and removes the healer's health bonus
    private void DetachHero(HeroUnit hero)
    {
        if (hero.HeroType == Hero.GateHero.HealerHero)
        {
            int newMaxHealth = Player.Instance.PlayerUnit[GateID].GateMaxHealth -= AddedHeroHealth;
            int newHealth = Player.Instance.PlayerUnit[GateID].GateHealth -= AddedHeroHealth;
            Player.Instance.PlayerUnit[GateID].GateMaxHealth = newMaxHealth;
            Player.Instance.PlayerUnit[GateID].GateHealth = newHealth;
            SetMaxHealth(newMaxHealth);
            SetHealth(newHealth);
            AddedHeroHealth = 0;
        }
        if (HeroUnit == hero)
            HeroUnit = null;
        if (Player.Instance.GateHero[GateID] == hero.gameObject)
            Player.Instance.GateHero[GateID] = null;
    }
    public void UpdateHeroPassive()
    {
        int currentMaxHealth = Player.Instance.PlayerUnit[GateID].GateMaxHealth - AddedHeroHealth;
        int currentHealth = Player.Instance.PlayerUnit[GateID].GateHealth - AddedHeroHealth;
        AddedHeroHealth = Mathf.RoundToInt(currentMaxHealth 
            * HeroSkill.GetPassive(HeroSkill.Passive.GATE_HEALTH));
        int newMaxHealth = Mathf.RoundToInt(currentMaxHealth + (currentMaxHealth * HeroSkill.GetPassive(HeroSkill.Passive.GATE_HEALTH)));
        int newHealth = currentHealth + (newMaxHealth - currentMaxHealth);
        newHealth = newHealth <= 0 ? 1 : newHealth;
        Player.Instance.PlayerUnit[GateID].GateMaxHealth = newMaxHealth;
        Player.Instance.PlayerUnit[GateID].GateHealth = newHealth;
        Player.Instance.Gate[GateID].SetMaxHealth(newMaxHealth);
        Player.Instance.Gate[GateID].SetHealth(newHealth);
    }

    public async Task<GameObject> SpawnHero()
    {
        if (Health <= 0) return null;
        Hero.GateHero wanted = Player.Instance.PlayerUnit[GateID].GateHero;
        if (wanted == Hero.GateHero.Empty) return null;

        if (HeroUnit != null && HeroUnit.HeroType == wanted)
            return HeroUnit.gameObject;

        Transform patrolRoot = _heroPatrolRoot;
        Vector3 spawnPosition = patrolRoot.position + new Vector3(0, .04f, 0);
        HeroUnit hero = await GateUnitPool.Instance.GetHero(wanted, spawnPosition);

        // The gate died, or the selection changed, while the hero was loading
        if (hero == null || this == null || IsDead) return null;
        if (Player.Instance.PlayerUnit[GateID].GateHero != wanted) return null;
        if (HeroUnit == hero) return hero.gameObject;

        // The hero may still be standing at another gate: move it here instead of making a copy
        Gate previousGate = hero.AssignedGate;
        if (previousGate != null && previousGate != this)
            previousGate.DetachHero(hero);

        // Hidden while it is moved: this stops its coroutines and makes its pathing restart from the new spot
        hero.gameObject.SetActive(false);
        hero.transform.SetParent(null, false);
        hero.transform.SetPositionAndRotation(spawnPosition, Quaternion.identity);
        if (hero.TryGetComponent(out Patrol patrol))
            for (int i = 0; i < 2; i++)
                patrol.targets[i] = patrolRoot.GetChild(i);
        hero.SetGate(this);
        hero.gameObject.SetActive(true);
        hero.ResetUnit();

        HeroUnit = hero;
        Player.Instance.GateHero[GateID] = hero.gameObject;

        // A healer moved from another gate took its health bonus with it (DetachHero above);
        // grant it here. Only on a move: at level start the saved max health already includes it.
        if (hero.HeroType == Hero.GateHero.HealerHero && previousGate != null && previousGate != this)
            UpdateHeroPassive();
        return hero.gameObject;
    }

    public async Task SpawnCannon()
    {
        if (Health <= 0) return;
        for (int i = 0; i < Player.Instance.PlayerUnit[GateID].Cannons; i++ )
        {
            if (Cannon[i] != null) continue;
            if (_cannonPoints == null || i >= _cannonPoints.Length)
            {
                Debug.LogWarning($"{name} has no cannon point for cannon {i}", this);
                return;
            }
            Transform point = _cannonPoints[i];
            CannonUnit cannon = await GateUnitPool.Instance.Get<CannonUnit>(GameResourcePath.CannonPPath, point.position, point.rotation, point);
            if (cannon == null) continue;
            if (this == null || IsDead)
            {
                GateUnitPool.Instance.Return(cannon);
                return;
            }
            cannon.SetGate(this);
            Cannon[i] = cannon;
        }
    }
    public async Task SpawnArcher()
    {
        if (Health <= 0) return;

        GateUnitEntity currentUnit = Player.Instance.PlayerUnit[GateID];
        ArcherUnit[] oldArcher = Archer;
        Archer = new ArcherUnit[currentUnit.Archers];
        
        if (currentUnit.Archers > 0 && oldArcher != null)
        {
            int copyLength = Mathf.Min(oldArcher.Length, currentUnit.Archers);
            for (int i = 0; i < copyLength; i++)
                Archer[i] = oldArcher[i];
        }

        for (int i = 0; i < Player.Instance.PlayerUnit[GateID].Archers; i++)
        {
            if (Archer[i] != null) continue;

            Transform platform = _archerPlatform;
            float spacing = Random.Range(0,  GameSettings.GateArcherSpacing);
            float xRange = Random.Range( GameSettings.GateArcherSpawnMargin.x, - GameSettings.GateArcherSpawnMargin.x);
            float zRange = Random.Range(0, - GameSettings.GateArcherSpawnMargin.y);
            Vector3 spawnOffset = IsLargeGate ?
                new Vector3(xRange + spacing, 0, zRange) :
                new Vector3(zRange, 0, xRange + spacing);
            ArcherUnit archer = await GateUnitPool.Instance.Get<ArcherUnit>(GameResourcePath.ArcherGateUnitPPath, platform.position + spawnOffset, platform.rotation);
            if (archer == null) continue;
            if (this == null || IsDead)
            {
                GateUnitPool.Instance.Return(archer);
                return;
            }

            archer.transform.localScale =  GameSettings.ArcherScaleOffset;
            archer.SetGate(this);
            Archer[i] = archer;
        }
    }

    #region Health
    public void TakeDamage(int damage)
    {
        // The gate stays in the scene after it dies, so mobs may still hold it as a target
        if (IsDead) return;
        HealthBar.TakeDamage(damage);
        Health = HealthBar.GetHealth();
        DamageTaken += damage;
        Player.Instance.PlayerUnit[GateID].GateHealth = Health;

        if (targetPoolCheckCoroutine == null && !IsDead && !AnyUnitsAttacking())
            StartTargetPoolCheck();

        SwapMesh();
    }

    private bool AnyUnitsAttacking()
    {
        for (int i = 0; i < Archer.Length; i++)
            if (Archer[i] != null && !Archer[i].Stats.HasDied && Archer[i].Stats.IsAttacking)
                return true;
        
        for (int i = 0; i < Cannon.Length; i++)
            if (Cannon[i] != null && !Cannon[i].Stats.HasDied && Cannon[i].Stats.IsAttacking)
                return true;
        
        if (HeroUnit != null && !HeroUnit.Stats.HasDied && HeroUnit.Stats.IsAttacking)
            return true;
        
        return false;
    }

    public void SetMaxHealth(int maxHealth)
    {
        MaxHealth = maxHealth;
        HealthBar.SetMaxHealth(maxHealth);
    }
    public void SetHealth(int health)
    {
        Health = health;
        HealthBar.SetHealth(health);
        SwapMesh();
    }
    public void Die()
    {
        if(IsDead) return;
        IsDead = true;
        _ = SwitchMeshLargeGate(GateMesh.LargeGateDamageLevel.Length - 1);
        _ = SwitchMeshSmallGate(GateMesh.SmallGateDamageLevel.Length - 1);
        // Stop the cached coroutine
        if (targetPoolCheckCoroutine != null)
        {
            StopCoroutine(targetPoolCheckCoroutine);
            targetPoolCheckCoroutine = null;
        }

        // Sounds/VFX are loaded async and may not exist yet if the gate dies early (or on reset)
        if (VFXGateDestruction != null)
        {
            VFXGateDestruction.gameObject.SetActive(true);
            VFXGateDestruction.Play();
        }
        if (SFXDie != null)
        {
            SFXDie.Play();

            // Release the clip handle AddSound took, after the destruction sound finishes.
            // On WebGL clips decode async; reading length before that logs
            // "Trying to get length of sound which is not loaded yet", so fall back to a fixed delay.
            AudioClip clip = SFXDie.clip;
            if (clip != null)
                AssetLoader.Instance.Release(clip, clip.loadState == AudioDataLoadState.Loaded ? clip.length : 3f);
        }

        // Disabled, not destroyed: the gate object and its references stay valid
        if (HealthBarTransform != null)
            HealthBarTransform.gameObject.SetActive(false);
        if (GateCollider != null)
            GateCollider.gameObject.SetActive(false);
        if (_bodyCollider != null)
            _bodyCollider.enabled = false;
        if (TryGetComponent(out Rigidbody body))
            body.detectCollisions = false;

        TargetPool.Clear();
        DestroyArchers();
        DestroyCannons();
        DestroyGateFlag();

        if (Player.Instance.GateHero[GateID] != null)
            Player.Instance.GateHero[GateID].GetComponent<HeroUnit>().Die();
        if (!IsLargeGate)
            _heroPatrolRoot.gameObject.SetActive(false);
        enabled = false;
    }
    private void DestroyGateFlag()
    {
        foreach(Transform flag in FlagTransform)
            flag.gameObject.SetActive(false);
    }

    private void DestroyArchers()
    {
        if (Player.Instance.PlayerUnit[GateID].Archers > 0)
        {
            for (int i = 0; i < Archer.Length; i++)
                if (Archer[i] != null)
                    Archer[i].Die();

            Player.Instance.PlayerUnit[GateID].Archers = 0;
        }
    }

    private void DestroyCannons()
    {
        if (Player.Instance.PlayerUnit[GateID].Cannons > 0)
        {
            // Hidden, not destroyed: the next cannon bought on another gate reuses them
            for (int i = 0; i < Cannon.Length; i++)
                if (Cannon[i] != null)
                {
                    GateUnitPool.Instance.Return(Cannon[i]);
                    Cannon[i] = null;
                }

            Player.Instance.PlayerUnit[GateID].Cannons = 0;
        }

    }

    #endregion

    #region Mesh

    private void SwapMesh()
    {
        if (Health > (LargeGate.BaseHealth * .2f)) return;
   
        if (Health < 1) Die();
        else
        {
            _ = SwitchMeshLargeGate(1);
            _ = SwitchMeshSmallGate(1);
        }
    }

    public async Task SwitchMeshLargeGate(int damageLevel)
    {
        if (!IsLargeGate) return;
        if (CurrentMesh > damageLevel) return;
        CurrentMesh = damageLevel;
        GateMeshFilter.mesh = await AssetLoader.Instance.Load<Mesh>
            (GameResourcePath.LargeGateMeshPPath + GateMesh.LargeGateDamageLevel[damageLevel]);


    }
    public async Task SwitchMeshSmallGate(int damageLevel)
    {
        if (IsLargeGate) return;
        if (CurrentMesh > damageLevel) return;
        CurrentMesh = damageLevel;
        GateMeshFilter.mesh = await AssetLoader.Instance.Load<Mesh>
        (GameResourcePath.SmallGateMeshPPath + GateMesh.SmallGateDamageLevel[damageLevel]);


    }
    #endregion

    // Called when a mob leaves one unit's range; keeps it while it attacks this
    // gate or any other live unit on the gate still covers it
    public void ReleaseIfOutOfRange(Mob mob)
    {
        if (mob.TargetGate == this) return;

        Vector3 position = mob.transform.position;
        if (Archer != null)
            for (int i = 0; i < Archer.Length; i++)
                if (IsCovering(Archer[i], position)) return;
        if (Cannon != null)
            for (int i = 0; i < Cannon.Length; i++)
                if (IsCovering(Cannon[i], position)) return;
        if (IsCovering(HeroUnit, position)) return;

        TargetPool.Remove(mob);
    }

    private static bool IsCovering(BaseGateUnit unit, Vector3 position) =>
        unit != null && !unit.Stats.HasDied && unit.IsInRange(position);

    public void StartTargetPoolCheck()
    {
        targetPoolCheckCoroutine ??= StartCoroutine(IETargetPoolCheck());
    }

    private IEnumerator IETargetPoolCheck()
    {
        int emptyCheckCounter = 0;
        const int MAX_EMPTY_CHECKS = 5; // Stop after 5 consecutive empty checks
        
        while (true)
        {
            // Check for dead mobs
            TargetPool.RemoveAll(target => target == null || !target.gameObject.activeSelf || target.Stats.Health <= 0);
            
            // Notify units if the target pool changes
            bool hasTargets = TargetPool.Count > 0;
            
            // Update all attached units
            UpdateUnitsAttackingState(hasTargets);
            
            if (!hasTargets)
            {
                emptyCheckCounter++;
                
                // If we've had several consecutive empty checks, stop the coroutine
                if (emptyCheckCounter >= MAX_EMPTY_CHECKS)
                {
                    // Reset attacking state for all units before stopping
                    ResetAllUnitsAttackingState();
                    targetPoolCheckCoroutine = null;
                    yield break; // Exit the coroutine
                }
                
                yield return EmptyPoolCheckInterval; // Wait a bit before checking again if no targets
            }
            else
            {
                emptyCheckCounter = 0; // Reset counter when we have targets
                yield return PoolCheckInterval; // Regular check interval
            }
        }
    }

    private void UpdateUnitsAttackingState(bool hasTargets)
    {
        // Update archers
        for (int i = 0; i < Archer.Length; i++)
            if (Archer[i] != null && !Archer[i].Stats.HasDied)
                if (hasTargets && !Archer[i].Stats.IsAttacking)
                    Archer[i].AttackTarget();
        // Update cannons
        for (int i = 0; i < Cannon.Length; i++)
            if (Cannon[i] != null && !Cannon[i].Stats.HasDied)
                if (hasTargets && !Cannon[i].Stats.IsAttacking)
                    Cannon[i].AttackTarget();

        // Update hero if present
        if (HeroUnit != null && !HeroUnit.Stats.HasDied)
            if (hasTargets && !HeroUnit.Stats.IsAttacking)
                HeroUnit.AttackTarget();
        
    }

    private void ResetAllUnitsAttackingState()
    {
        // Reset archers
        for (int i = 0; i < Archer.Length; i++)
            if (Archer[i] != null && !Archer[i].Stats.HasDied)
                Archer[i].Stats.IsAttacking = false;
        
        // Reset cannons
        for (int i = 0; i < Cannon.Length; i++)
            if (Cannon[i] != null && !Cannon[i].Stats.HasDied)
                Cannon[i].Stats.IsAttacking = false;
        
        // Reset hero if present
        if (HeroUnit != null && !HeroUnit.Stats.HasDied)
            HeroUnit.Stats.IsAttacking = false;
    }

  
}
