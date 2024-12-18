using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Pathfinding;

public class Gate : MonoBehaviour
{
    static Vector3 HealthBarSizeOffset = new Vector3(.2f, .3f, .3f);
    static Vector3 HeroSpawnOffset = new Vector3(0, 5, 0);
    static float HealthBarOffset = 3f;

    const string ArrowProjectilePath = "Prefabs/Objects/Arrow";
    const string CannonballProjectilePath = "Prefabs/Objects/CannonBall";
    const string HealthBarPrefabPath = "Prefabs/UI/HealthBar";
    const string HeroPrefabPath = "Prefabs/Hero/";

    [Header("Variables")]
    public int GateID;
    public bool IsLargeGate;
    public Mob _archerTargetMob { get; private set; }
    public Mob _cannonTargetMob { get; private set; }
    public HealthSystem HealthSystem { get; private set; }
  
    public int Health {  get; private set; }
    public int MaxHealth {  get; private set; }

    public int AllowedArchers = 20;
    public int AllowedCannons = 2;

    private HealthBar _healthBar;
    private Transform _currentTargetTransform;

    private MeshFilter _gateMeshFilter;

    public List<Mob> _targetPool = new List<Mob>();

    public void SpawnHealthBar()
    {
        HealthSystem healthSystem = new HealthSystem(Player.Instance.OwnedGateUnit[GateID].GateMaxHealth);
        HealthSystem = healthSystem;
        Health = healthSystem.GetHealth();
        Transform healthBarTransform = Instantiate(Resources.Load<GameObject>(HealthBarPrefabPath).transform,
            transform.position + new Vector3(0, IsLargeGate ? HealthBarOffset : HealthBarOffset -1, 0), Quaternion.identity);
        _healthBar = healthBarTransform.GetComponent<HealthBar>();
        healthBarTransform.localScale = HealthBarSizeOffset;
        _healthBar.Setup(healthSystem);
    }

    public void GateSetUp()
    {
        SpawnHealthBar();
        _gateMeshFilter = GetComponent<MeshFilter>();
        GetComponent<SphereCollider>().radius = IsLargeGate ? LargeGate.GateRadius : SmallGate.GateRadius;
        Player.Instance.Gate[GateID] = this;
        Player.Instance.OwnedGateUnit[GateID].GateID = GateID;
        SpawnHero();
        
    }
    public void CheckGateHero()
    {
        if (Player.Instance.OwnedGateUnit[GateID].GateHero == Hero.GateHero.Empty)
            Destroy(Player.Instance.GateHero[GateID]);
        else
            SpawnHero();
    }

    public void SpawnHero()
    {
        if (Player.Instance.OwnedGateUnit[GateID].GateHero == Hero.GateHero.Empty) return;      
        GameObject gateHero = Instantiate(Resources.Load<GameObject>(
        HeroPrefabPath + Player.Instance.OwnedGateUnit[GateID].GateHero),
        transform.GetChild(2).position, Quaternion.identity);
        for (int i = 0; i < transform.childCount - 1; i++)
            gateHero.GetComponent<Patrol>().targets[i] = transform.GetChild(i);
        Player.Instance.GateHero[GateID] = gateHero;
    }

    public void TakeDamage(int damage)
    {
        HealthSystem.Damage(damage);
        Health = HealthSystem.GetHealth();
        Player.Instance.OwnedGateUnit[GateID].GateHealth = Health;
        SwapMesh();
    }
    public void SetMaxHealth(int maxHealth)
    {
        MaxHealth = maxHealth;
        HealthSystem.SetMaxHealth(maxHealth);
    }
    public void SetHealth(int health)
    {
        Health = health;
        HealthSystem.SetHealth(health);
        SwapMesh();
    }

    public void SetTarget(Transform targetTransform) => _currentTargetTransform = targetTransform;

    public void Die()
    {
        SwitchMeshLargeGate(GateMesh.LargeGateDamageLevel.Length - 1);
        SwitchMeshSmallGate(GateMesh.LargeGateDamageLevel.Length - 1);
        _healthBar.gameObject.SetActive(false);
        transform.GetComponent<Collider>().enabled = false;
    }

    private void SwapMesh()
    {
        if (Health > (LargeGate.BaseHealth * .2f)) return;
        SwitchMeshLargeGate(1);
        SwitchMeshSmallGate(1);
        if (Health < 1) Die();
    }

    private void SavedGateData()
    {
        int gatehealth = Player.Instance.OwnedGateUnit[GateID].GateHealth;
        Health = gatehealth;
        HealthSystem.SetHealth(gatehealth);
        SwapMesh();
    }
    private void Start()
    {
        GateSetUp();
        SavedGateData();
    }
  
    public GateUnit OnMouseClick()
    {
        if (GameManager.Instance.PlayerReady) return null;
        return Player.Instance.OwnedGateUnit[GateID];

    }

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
      

        while (_target.Health > 1 && HealthSystem.GetHealth() > 1)
        {
            for (int i = 0; i < Player.Instance.OwnedGateUnit[GateID].Archers; i++)
            {
                if (_target == null) yield break;
                Vector3 chaoticOffset = new Vector3(Random.Range(-1, 1), 0, Random.Range(-.4f, .4f));
                Instantiate(Resources.Load<GameObject>(ArrowProjectilePath),
                   (transform.position + chaoticOffset) + projectileOffset, Quaternion.identity)
                .GetComponent<Projectile>().SetTarget(_target.transform, this);

                yield return new WaitForSeconds(0.05f);
            }
         

            yield return new WaitForSeconds((Unit.Archer.BaseAttackSpeed - archerUpgrade) + attackSpeedBuff);

        }
    }
    private IEnumerator CannonShoot(Mob _target)
    {
        Vector3 projectileOffset = IsLargeGate ?
        new Vector3(LargeGate.ProjectileOffsetX, LargeGate.ProjectileOffsetY, LargeGate.ProjectileOffsetZ) :
        new Vector3(SmallGate.ProjectileOffsetX, SmallGate.ProjectileOffsetY + LargeGate.ProjectileOffsetZ);

        float cannonUpgrade = Unit.Cannon.BaseAttackSpeed * (Player.Instance.GetUnitLevel(UnitLevelType.CannonSpeed) * .1f);

        while (_target.Health > 1 && HealthSystem.GetHealth() > 1)
        {
            for (int i = 0; i < Player.Instance.OwnedGateUnit[GateID].Cannons; i++)
            {
                if (_target == null) yield break;
                Vector3 chaoticOffset = new Vector3(Random.Range(-.5f, .5f), 0, Random.Range(-.4f, .4f));
                Projectile projectile = Instantiate(Resources.Load<GameObject>(CannonballProjectilePath),
                     (transform.position + chaoticOffset) + projectileOffset, Quaternion.identity).GetComponent<Projectile>();          
                projectile.SetTarget(_target.transform, this);
                projectile.Launch(transform);
                yield return new WaitForSeconds(0.05f);
            }
            yield return new WaitForSeconds(Unit.Cannon.BaseAttackSpeed - cannonUpgrade);
        }
    }

    public void SwitchMeshLargeGate(int damageLevel)
    {
        if (!IsLargeGate) return;
        _gateMeshFilter.mesh = Resources.Load<Mesh>(GateMesh.LargeGateMeshPrefabPath + GateMesh.LargeGateDamageLevel[damageLevel]);
    }
    public void SwitchMeshSmallGate(int damageLevel)
    {
        if (IsLargeGate) return;
        for (int i = 0; i < transform.childCount; i++)
            transform.GetChild(i).GetComponent<MeshFilter>().mesh =
                Resources.Load<Mesh>(GateMesh.SmallGateMeshPrefabPath + GateMesh.SmallGateDamageLevel[damageLevel] + transform.GetChild(i).name.ToString());
    }
    public void ReleaseFromPool(Mob mob)
    {
        int index = _targetPool.IndexOf(mob);
        if(index >= 0)
        _targetPool.RemoveAt(index);
    }
    private Mob PickTargetFromPool()
    {
        int i = Random.Range(0, _targetPool.Count);
        if (_targetPool[i] != null)
        return _targetPool[i];
        return PickTargetFromPool();
    }
    public void OnTriggerEnter(Collider collision)
    {
        if (collision.TryGetComponent(out Mob mob))
        {
            _targetPool.Add(mob);
            mob.GetAggro(this);
            if (_archerTargetMob == null)
            {
                _archerTargetMob = PickTargetFromPool();
                StartCoroutine(ArcherShoot(_archerTargetMob));
            }
            if (_cannonTargetMob == null)
            {
                _cannonTargetMob = PickTargetFromPool();
                StartCoroutine(CannonShoot(_cannonTargetMob));
            }
            
        }
    }


}
