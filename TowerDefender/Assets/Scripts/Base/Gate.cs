using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Gate : MonoBehaviour
{
    static Vector3 HealthBarSizeOffset = new Vector3(.2f, .3f, .3f);
    static float HealthBarOffset = 2f;

    const string ArrowProjectilePath = "Prefabs/Arrow";
    const string CannonballProjectilePath = "Prefabs/CannonBall";
    const string HealthBarPrefabPath = "Prefabs/HealthBar";

    [Header("Variables")]
    public int GateID;
    public bool IsLargeGate;
    public Mob _targetMob { get; private set; }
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
        HealthSystem healthSystem = new HealthSystem(100);
        HealthSystem = healthSystem;
        Health = healthSystem.GetHealth();
        Transform healthBarTransform = Instantiate(Resources.Load<GameObject>(HealthBarPrefabPath).transform,
            transform.position + new Vector3(0, HealthBarOffset, 0), Quaternion.identity);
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
    }

    public void TakeDamage(int damage)
    {
        HealthSystem.Damage(damage);
        Health = HealthSystem.GetHealth();
        Player.Instance.OwnedGateUnit[GateID].GateHealth = Health;
        if (Health > (LargeGate.BaseHealth * .2f)) return;
        SwitchMeshLargeGate(1);
        SwitchMeshSmallGate(1);
        
 
        if (Health < 1) Die();
    }


    public void SetTarget(Transform targetTransform) => _currentTargetTransform = targetTransform;

    public void Die()
    {
        SwitchMeshLargeGate(GateMesh.LargeGateDamageLevel.Length - 1);
        SwitchMeshSmallGate(GateMesh.LargeGateDamageLevel.Length - 1);
        _healthBar.gameObject.SetActive(false);
        transform.GetComponent<Collider>().enabled = false;
    }

    private void Awake()
    {
        GateSetUp();
    }
  
    public GateUnit OnMouseClick()
    {
        if (GameManager.Instance.PlayerReady) return null;
        return Player.Instance.OwnedGateUnit[GateID];

    }

    private IEnumerator AttackTarget()
    {
        while (_targetMob.Health > 0 && HealthSystem.GetHealth() > 1 && _targetMob != null)
        {
            StartCoroutine(ArcherShoot());
            StartCoroutine(CannonShoot());

            yield return new WaitForSeconds(Player.Instance.OwnedGateUnit[GateID].GateReloadSpeed);
        }

    }

    private IEnumerator ArcherShoot()
    {
        Vector3 projectileOffset = IsLargeGate ?
                new Vector3(LargeGate.ProjectileOffsetX, LargeGate.ProjectileOffsetY, LargeGate.ProjectileOffsetZ) :
                new Vector3(SmallGate.ProjectileOffsetX, SmallGate.ProjectileOffsetY + LargeGate.ProjectileOffsetZ);
        for (int i = 0; i < Player.Instance.OwnedGateUnit[GateID].Archers; i++)
        {
            if (CheckMobState(_targetMob))
                yield break;

            Instantiate(Resources.Load<GameObject>(ArrowProjectilePath), transform.position + projectileOffset, Quaternion.identity)
            .GetComponent<Projectile>().SetTarget(PickTargetFromPool());

            yield return new WaitForSeconds(Unit.Archer.BaseAttackSpeed);
        }
    }

    private IEnumerator CannonShoot()
    {
        Vector3 projectileOffset = IsLargeGate ?
         new Vector3(LargeGate.ProjectileOffsetX, LargeGate.ProjectileOffsetY, LargeGate.ProjectileOffsetZ) :
         new Vector3(SmallGate.ProjectileOffsetX, SmallGate.ProjectileOffsetY + LargeGate.ProjectileOffsetZ);
        for (int i = 0; i < Player.Instance.OwnedGateUnit[GateID].Cannons; i++)
        {
            if (CheckMobState(_targetMob))
                yield break;
           
            Projectile projectile = Instantiate(Resources.Load<GameObject>(CannonballProjectilePath),
                transform.position + projectileOffset, Quaternion.identity).GetComponent<Projectile>();
            projectile.SetTarget(PickTargetFromPool());
            projectile.Launch(transform);
            yield return new WaitForSeconds(Unit.Cannon.BaseAttackSpeed);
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
    private bool CheckMobState(Mob mob)
    {
        if (_targetMob != null) return false;
        if (mob.Health > 0) return false;
        if (_targetPool.IndexOf(mob) > _targetPool.Count) return true;
        _targetPool.RemoveAt(_targetPool.IndexOf(mob));
        return true;
    }
    private Transform PickTargetFromPool()
    {
        int i = Random.Range(0, _targetPool.Count);
        if (_targetPool[i] != null)
        return _targetPool[i].transform;
        return PickTargetFromPool();
    }
    public void OnTriggerEnter(Collider collision)
    {
        if (collision.TryGetComponent(out Mob mob))
        {
            _targetPool.Add(mob);
            _targetMob = mob;
            StartCoroutine(AttackTarget());
        }
    }


}
