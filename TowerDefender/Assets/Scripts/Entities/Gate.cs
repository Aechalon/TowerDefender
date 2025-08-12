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

    private Coroutine targetPoolCheckCoroutine;

    private void Awake()
    {
        TargetPool = new List<Mob>();
        Transform flagParent = transform.GetChild(3);
        FlagTransform = new Transform[flagParent.childCount];
        for (int i = 0; i < flagParent.childCount; i++)
            FlagTransform[i] = flagParent.GetChild(i);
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
        GateMeshFilter = transform.GetChild(0).GetComponent<MeshFilter>();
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
        if (Player.Instance.GateHero[GateID] != null && 
            Player.Instance.PlayerUnit[GateID].GateHero != Player.Instance.GateHero[GateID].GetComponent<HeroUnit>().HeroType && 
            Player.Instance.PlayerUnit[GateID].GateHero != Hero.GateHero.Empty)
        {
            DestroyHero();
            GameObject newHero = await SpawnHero();
            Player.Instance.GateHero[GateID] = newHero;
            return;
        }
        
        if (Player.Instance.PlayerUnit[GateID].GateHero == Hero.GateHero.Empty)
            DestroyHero();
        else
            _ = SpawnHero();
    }
    public void DestroyHero()
    {
        if (Player.Instance.GateHero[GateID] != null) 
        if (Player.Instance.GateHero[GateID].GetComponent<HeroUnit>().HeroType == Hero.GateHero.HealerHero)
        {
            int newMaxHealth = Player.Instance.PlayerUnit[GateID].GateMaxHealth -= AddedHeroHealth;
            int newHealth = Player.Instance.PlayerUnit[GateID].GateHealth -= AddedHeroHealth;
            Player.Instance.PlayerUnit[GateID].GateMaxHealth = newMaxHealth;
            Player.Instance.PlayerUnit[GateID].GateHealth = newHealth;
            Player.Instance.Gate[GateID].SetMaxHealth(newMaxHealth);
            Player.Instance.Gate[GateID].SetHealth(newHealth);
            AddedHeroHealth = 0;
        }
        Destroy(Player.Instance.GateHero[GateID]);
       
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
        if (Player.Instance.PlayerUnit[GateID].GateHero == Hero.GateHero.Empty) return null;

        if (Player.Instance.GateHero[GateID] != null && 
            Player.Instance.GateHero[GateID].GetComponent<HeroUnit>().HeroType == 
            Player.Instance.PlayerUnit[GateID].GateHero) 
            return Player.Instance.GateHero[GateID];

        GameObject hero = await AssetLoader.Instance.Spawn(
            GameResourcePath.HeroPPath + Player.Instance.PlayerUnit[GateID].GateHero + ".prefab",
            transform.GetChild(1).position + new Vector3(0, .04f, 0), 
            Quaternion.identity);

        if (hero != null)
        {
            HeroUnit = hero.GetComponent<HeroUnit>();
            
            for (int i = 0; i < 2; i++)
                if(hero.TryGetComponent(out Patrol patrol))
                    patrol.targets[i] = transform.GetChild(1).transform.GetChild(i);
            
            HeroUnit.SetGate(this);
            Player.Instance.GateHero[GateID] = hero;
        }

        return hero;
    }

    public async Task SpawnCannon()
    {
        if (Health <= 0) return;
        for (int i = 0; i < Player.Instance.PlayerUnit[GateID].Cannons; i++ )
        {
            if (Cannon[i] != null) continue;
            CannonUnit cannon = (await AssetLoader.Instance.Spawn(GameResourcePath.CannonPPath, transform.position, transform.rotation, transform))
                .GetComponent<CannonUnit>();
            cannon.SetGate(this);
            cannon.transform.localPosition +=  GameSettings.CannonPositionOffset[i];
            cannon.transform.localScale +=  GameSettings.CannonScaleOffset;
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

            Transform platform = transform.GetChild(2);
            float spacing = Random.Range(0,  GameSettings.GateArcherSpacing);
            float xRange = Random.Range( GameSettings.GateArcherSpawnMargin.x, - GameSettings.GateArcherSpawnMargin.x);
            float zRange = Random.Range(0, - GameSettings.GateArcherSpawnMargin.y);
            Vector3 spawnOffset = IsLargeGate ?
                new Vector3(xRange + spacing, 0, zRange) :
                new Vector3(zRange, 0, xRange + spacing);
            ArcherUnit archer = (await AssetLoader.Instance.Spawn(GameResourcePath.ArcherGateUnitPPath, platform.position + spawnOffset, platform.rotation))
                .GetComponent<ArcherUnit>();
   
            archer.transform.localScale =  GameSettings.ArcherScaleOffset;
            archer.SetGate(this);
            Archer[i] = archer;
        }
    }

    #region Health
    public void TakeDamage(int damage)
    {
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

        VFXGateDestruction.gameObject.SetActive(true);
        VFXGateDestruction.Play();
        SFXDie.Play();

        AssetLoader.Instance.Release(SFXDie);

        HealthBarTransform.gameObject.SetActive(false);
        GateCollider.gameObject.SetActive(false);
        GetComponent<BoxCollider>().enabled = false;
        
        Destroy(transform.GetComponent<Rigidbody>());
        DestroyArchers();
        DestroyCannons();   
        DestroyGateFlag();

        if (Player.Instance.GateHero[GateID] != null)
        Player.Instance.GateHero[GateID].GetComponent<HeroUnit>().Die();
        if(!IsLargeGate)
        transform.GetChild(1).gameObject.SetActive(false);
        Destroy(this);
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
            for (int i = 0; i < Cannon.Length; i++)
                if (Cannon[i] != null)
                    Destroy(Cannon[i].transform.gameObject);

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
                
                yield return new WaitForSeconds(1f); // Wait a bit before checking again if no targets
            }
            else
            {
                emptyCheckCounter = 0; // Reset counter when we have targets
                yield return new WaitForSeconds(3f); // Regular check interval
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
