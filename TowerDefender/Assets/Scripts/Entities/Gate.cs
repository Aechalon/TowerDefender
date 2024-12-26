using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Pathfinding;

public class Gate : MonoBehaviour
{
 
    static Vector3 HeroSpawnOffset = new Vector3(0, 5, 0);
    static Vector3 GateColliderOffset = new Vector3(0, -.3f, 0);
    static Vector3 CannonScaleOffset = new Vector3(2, 2, 2);
    static Vector3[] CannonPositionOffset = new Vector3[2]
    {
        new Vector3(-7.5f, 10, -1.5f),
        new Vector3(8.5f, 10, -1.5f)
    };


    #region HealthBar Variables
    public int Health;
    public int MaxHealth;
    public BaseHealthBar HealthBar {  get; private set; }
    public Transform HealthBarTransform{ get; private set; }
    static Vector3 HealthBarScale = new Vector3(.15f, .1f, .1f);
    static Vector3 LargeGateHealthBarPositionOffset = new Vector3(0.1f, 1.63f, -.6f);
    static Vector3 SmallGateHealthBarPositionOffset = new Vector3(0, 1f, 0f);
    #endregion


    const string ArrowProjectilePath = "Prefabs/Objects/Arrow";
    const string CannonballProjectilePath = "Prefabs/Objects/CannonBall";
    const string CannonPrefabPath = "Prefabs/Unit/Cannon";
    const string HeroPrefabPath = "Prefabs/Hero/";
    const string GateColliderPrefab = "Prefabs/Objects/GateCollider";

    [Header("Variables")]
    public int GateID;
    public bool IsLargeGate;
    public bool CheckingPool {  get; private set; } 
    public HeroUnit HeroUnit { get; private set; }
    public Mob ArcherTargetMob {  get; private set; }
    public Mob CannonTargetMob {  get; private set; }

    public GateCollider GateCollider { get; private set; }
    public CannonUnit[] Cannon { get; private set; }


    public int AllowedArchers = 20;
    public int AllowedCannons = 2;

    private MeshFilter _gateMeshFilter;
    public List<Mob> TargetPool = new List<Mob>();


    private void Start()
    {
        RetrieveGateData();
        GateSetUp();
    }

    private void RetrieveGateData()
    {
        Transform healthBarTransform = Instantiate(Resources.Load<GameObject>(HealthSystem.HealthBarPrefabPath),
        transform.position +
        (IsLargeGate ? LargeGateHealthBarPositionOffset : SmallGateHealthBarPositionOffset), Quaternion.identity, null).transform;
        healthBarTransform.localScale = HealthBarScale;
        HealthBarTransform = healthBarTransform;
        HealthBar = healthBarTransform.GetComponent<BaseHealthBar>().Setup(Player.Instance.OwnedGateUnit[GateID].GateHealth,
            HealthBarTransform);


        _gateMeshFilter = GetComponent<MeshFilter>();
        int gatehealth = Player.Instance.OwnedGateUnit[GateID].GateHealth;
        Health = gatehealth;
        MaxHealth = Player.Instance.OwnedGateUnit[GateID].GateMaxHealth;
        HealthBar.SetHealth(Health);
        HealthBar.SetMaxHealth(MaxHealth);
        SwapMesh();
    }
    public void GateSetUp()
    {
        AllowedCannons = IsLargeGate ? LargeGate.AllowedCannons : SmallGate.AllowedCannons;
        AllowedArchers = IsLargeGate ? LargeGate.AllowedArchers : SmallGate.AllowedArchers;
        Cannon = new CannonUnit[LargeGate.AllowedCannons];
        GameObject GateColliderChild =
            Instantiate(Resources.Load<GameObject>(GateColliderPrefab), transform.position + GateColliderOffset, transform.rotation);
        GateColliderChild.GetComponent<SphereCollider>().radius = IsLargeGate ? LargeGate.GateRadius : SmallGate.GateRadius;
        GateCollider = GateColliderChild.GetComponent<GateCollider>();
        GateCollider.SetOwner(this);
        Player.Instance.Gate[GateID] = this;
        Player.Instance.OwnedGateUnit[GateID].GateID = GateID;
        SpawnCannon();
        SpawnHero();
    }
    public void CheckGateHero()
    {
        if (Player.Instance.GateHero[GateID] != null && Player.Instance.OwnedGateUnit[GateID].GateHero != Player.Instance.GateHero[GateID]
            .GetComponent<HeroUnit>().HeroType && Player.Instance.OwnedGateUnit[GateID].GateHero != Hero.GateHero.Empty)
        {
            Destroy(Player.Instance.GateHero[GateID]);
            GameObject newHero = SpawnHero();
            Player.Instance.GateHero[GateID] = newHero;
            return;
        }
        if (Player.Instance.OwnedGateUnit[GateID].GateHero == Hero.GateHero.Empty)
            Destroy(Player.Instance.GateHero[GateID]);
        else
            SpawnHero();
    }

    public GameObject SpawnHero()
    {
        if (Health <= 0) return null;
        if (Player.Instance.OwnedGateUnit[GateID].GateHero == Hero.GateHero.Empty) return null;

        if (Player.Instance.GateHero[GateID] != null && 
            Player.Instance.GateHero[GateID].GetComponent<HeroUnit>().HeroType == 
            Player.Instance.OwnedGateUnit[GateID].GateHero) 
            return Player.Instance.GateHero[GateID];

        GameObject gateHero = Instantiate(Resources.Load<GameObject>(
        HeroPrefabPath + Player.Instance.OwnedGateUnit[GateID].GateHero),
        transform.GetChild(2).position + new Vector3(0,.2f,0), Quaternion.identity);
        HeroUnit = gateHero.GetComponent<HeroUnit>();
        for (int i = 0; i < transform.childCount - (2 + Player.Instance.OwnedGateUnit[GateID].Cannons); i++)
            gateHero.GetComponent<Patrol>().targets[i] = transform.GetChild(i);
        gateHero.GetComponent<HeroUnit>().SetGate(this);

        return Player.Instance.GateHero[GateID] = gateHero;
    }

    public void SpawnCannon()
    {
        if (Health <= 0) return;
        for (int i = 0; i < Player.Instance.OwnedGateUnit[GateID].Cannons; i++ )
        {
            if (Cannon[i] != null) continue;
            CannonUnit cannon = Instantiate(Resources.Load<GameObject>(CannonPrefabPath),
            transform.position, transform.rotation, transform).GetComponent<CannonUnit>();
            cannon.transform.localPosition += CannonPositionOffset[i];
            cannon.transform.localScale += CannonScaleOffset;
            Cannon[i] = cannon;
        }
    }

    #region Health
    public void TakeDamage(int damage)
    {
        HealthBar.TakeDamage(damage);
        Health = HealthBar.GetHealth();
        Player.Instance.OwnedGateUnit[GateID].GateHealth = Health;
        SwapMesh();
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
        SwitchMeshLargeGate(GateMesh.LargeGateDamageLevel.Length - 1);
        SwitchMeshSmallGate(GateMesh.LargeGateDamageLevel.Length - 1);
        if(HealthBar != null)
        Destroy(HealthBarTransform.gameObject, 2f);
        Debug.Log("destroyed");
        Destroy(transform.GetComponent<Rigidbody>());
        if (Player.Instance.GateHero[GateID] != null)
        Player.Instance.GateHero[GateID].GetComponent<HeroUnit>().Die();
        Destroy(this);
    }
    #endregion

    #region IENumerators

    private IEnumerator ArcherShoot(Mob _target)
    {
        Vector3 projectileOffset = IsLargeGate ?
        new Vector3(LargeGate.ProjectileOffsetX, LargeGate.ProjectileOffsetY, LargeGate.ProjectileOffsetZ) :
        new Vector3(SmallGate.ProjectileOffsetX, SmallGate.ProjectileOffsetY + LargeGate.ProjectileOffsetZ);

        #region ArcherBuff
        float attackSpeedBuff = (Player.Instance.OwnedGateUnit[GateID].GateHero ==
            Hero.GateHero.ArcherHero ? (Hero.ArcherHero.AttackSpeedBuff / Unit.Multiplier) : 0);
        float archerUpgrade = Unit.Archer.BaseAttackSpeed * (Player.Instance.GetUnitLevel(UnitLevelType.ArcherSpeed) * .1f);
        #endregion
        while (_target.Health > 1 && HealthBar.GetHealth() > 1)
        {
            if (_target == null) yield break;
            Vector3 chaoticOffset = new Vector3(Random.Range(-1, 1), 0, Random.Range(-.4f, .4f));
            Instantiate(Resources.Load<GameObject>(ArrowProjectilePath),
               (transform.position + chaoticOffset) + projectileOffset, Quaternion.identity)
            .GetComponent<Projectile>().SetTarget(_target.transform, this);
            yield return new WaitForSeconds(0.05f);
          
            yield return new WaitForSeconds((Unit.Archer.BaseAttackSpeed - archerUpgrade) + attackSpeedBuff);
        }
    }
    private IEnumerator CannonShoot(Mob _target, CannonUnit cannon )
    {
        float cannonUpgrade = Unit.Cannon.BaseAttackSpeed * (Player.Instance.GetUnitLevel(UnitLevelType.CannonSpeed) * .1f);

        while (_target.Health > 1 && HealthBar.GetHealth() > 1)
        {
            if (_target == null) yield break;
            cannon.SetTarget(_target);
            cannon.LookAtTarget(_target);
            Projectile projectile = Instantiate(Resources.Load<GameObject>(CannonballProjectilePath),
                 cannon.FirePoint.transform.position, Quaternion.identity).GetComponent<Projectile>();
            projectile.SetTarget(_target.transform, this);
            projectile.Launch(cannon.FirePoint.transform);
            yield return new WaitForSeconds(0.05f);

            yield return new WaitForSeconds(Unit.Cannon.BaseAttackSpeed - cannonUpgrade);
        }
    }
    #endregion

    #region Mesh
    private void SwapMesh()
    {
        if (Health > (LargeGate.BaseHealth * .2f)) return;
        SwitchMeshLargeGate(1);
        SwitchMeshSmallGate(1);
        if (Health < 1) Die();
    }

    public void SwitchMeshLargeGate(int damageLevel)
    {
        if (!IsLargeGate) return;
        _gateMeshFilter.mesh = Resources.Load<Mesh>(GateMesh.LargeGateMeshPrefabPath + GateMesh.LargeGateDamageLevel[damageLevel]);
        transform.GetChild(2).gameObject.SetActive(damageLevel < 2);
    }
    public void SwitchMeshSmallGate(int damageLevel)
    {
        if (IsLargeGate) return;
        for (int i = 0; i < transform.childCount; i++)
            transform.GetChild(i).GetComponent<MeshFilter>().mesh =
                Resources.Load<Mesh>(GateMesh.SmallGateMeshPrefabPath + GateMesh.SmallGateDamageLevel[damageLevel] + transform.GetChild(i).name.ToString());
    }
    #endregion

    #region Mob Pooling

    public void ReleaseFromPool(Mob mob)
    {
        int index = TargetPool.IndexOf(mob);
        if (index >= 0)
            TargetPool.RemoveAt(index);
    }
    public Mob PickTargetFromPool()
    {
        int i = Random.Range(0, TargetPool.Count);
        if (TargetPool[i] != null)
            return TargetPool[i];
        return null;
    }

    public IEnumerator IEStartShoot()
    {
        while(TargetPool.Count > 0)
        {
            if (ArcherTargetMob == null)
            {
                for (int i = 0; i < Player.Instance.OwnedGateUnit[GateID].Archers; i++)
                {
                    ArcherTargetMob = PickTargetFromPool();
                    StartCoroutine(ArcherShoot(ArcherTargetMob));
                }
            }
            if (CannonTargetMob == null)
            {
                CannonTargetMob = PickTargetFromPool();
                for (int i = 0; i < Player.Instance.OwnedGateUnit[GateID].Cannons; i++)
                    StartCoroutine(CannonShoot(CannonTargetMob, Player.Instance.Gate[GateID].Cannon[i]));
            }
            if (HeroUnit != null && HeroUnit.TargetMob == null )
            {
                Mob mob = PickTargetFromPool();
                HeroUnit.TargetMob = mob;
                HeroUnit.ActivateSkill(mob);
            }
            yield return new WaitForEndOfFrame();
        }


        if (CheckingPool) yield break;
        CheckingPool = true;
        StartCoroutine(TargetPoolCheck());
    }
    private IEnumerator TargetPoolCheck()
    {
        while(TargetPool.Count > 0)
        {
            for (int i = 0; i < TargetPool.Count; i++)
                if (TargetPool[i] == null)
                    TargetPool.RemoveAt(i);
                else
                    StartCoroutine(IEStartShoot());

            yield return new WaitForSeconds(3);
        }
        CheckingPool = false;
    }
    #endregion


   
}
