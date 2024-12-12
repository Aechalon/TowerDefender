using UnityEngine;
using System.Collections;

public class Gate : MonoBehaviour
{
    [Header("Variables")]
    public int GateID;
    public bool IsLargeGate;
    public bool HasHero { get; private set; }
    public Mob _targetMob { get; private set; }

    public HealthSystem HealthSystem { get; private set; }
    public int Health {  get; private set; }
    public int MaxHealth {  get; private set; }
    public Vector3 HealthBarSizeOffset = new Vector3(.1f,.1f,.1f);
    public float HealthBarOffset = 1f;

    public int AllowedArchers = 20;
    public int AllowedCannons = 2;

    private HealthBar _healthBar;
    private Transform _currentTargetTransform;
    private SpriteRenderer _spriteRenderer;
    private string _healthBarPrefabPath = "Prefabs/HealthBar";
    [HideInInspector] public string ArrowProjectilePath = "Prefabs/Arrow";
    [HideInInspector] public string CanonballProjectilePath = "Prefabs/CanonBall";

    public void SpawnHealthBar()
    {
        HealthSystem healthSystem = new HealthSystem(IsLargeGate ? LargeGate.BaseHealth : SmallGate.BaseHealth );
        HealthSystem = healthSystem;
        Health = healthSystem.GetHealth();
        MaxHealth = IsLargeGate ? LargeGate.BaseHealth : SmallGate.BaseHealth;
        Transform healthBarTransform = Instantiate(Resources.Load<GameObject>(_healthBarPrefabPath).transform,
            transform.position + new Vector3(0, HealthBarOffset, 0), Quaternion.identity);
        healthBarTransform.localScale = HealthBarSizeOffset;
        _healthBar = healthBarTransform.GetComponent<HealthBar>();
        _healthBar.Setup(healthSystem);

    }

    public void GateSetUp()
    {
        SpawnHealthBar();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        
        GetComponent<SphereCollider>().radius = IsLargeGate ? LargeGate.GateRadius : SmallGate.GateRadius;
        //AllowedCannons = IsLargeGate ? LargeGate.AllowedCanons : SmallGate.AllowedCanons;
        //AllowedArchers = IsLargeGate ? LargeGate.AllowedArchers : SmallGate.AllowedArchers;

        Player.Instance.Gate[GateID] = this;
        Player.Instance.OwnedGateUnit[GateID].GateID = GateID;

        HealthSystem.Damage(Player.Instance.Gate[GateID].Health - (IsLargeGate ? LargeGate.BaseHealth : SmallGate.BaseHealth));
        Health = HealthSystem.GetHealth();
    }

    public void TakeDamage(int damage)
    {
        HealthSystem.Damage(damage);
        Health = HealthSystem.GetHealth();
        Player.Instance.OwnedGateUnit[GateID].GateHealth = Health;
        if (Health < 1) Die();
    }


    public void SetTarget(Transform targetTransform) => _currentTargetTransform = targetTransform;

    public void Die()
    {
      //  SwapSprite(HealthSystem.GetHealth());
        _healthBar.gameObject.SetActive(false);
        transform.GetComponent<Collider>().enabled = false;
    }

    private void Start()
    {
        GateSetUp();
    }
    /*
    private void SwapSprite(float health)
    {
        string includeSideString = _isSide ? "Side" : string.Empty;
        string gateString = (health > 0) ? _gateFixSpritePath : _gateBrokenSpritePath;
        _spriteRenderer.sprite = Resources.Load<Sprite>(_textureFolderPath + includeSideString + gateString);
    }
    */
    public GateUnit OnMouseClick()
    {
        if (GameManager.Instance.PlayerReady) return null;
        return Player.Instance.OwnedGateUnit[GateID];
       // Handler.SetSelectedGate(this, GateUnit.Type.ToString());
      //  Handler.SetRestriction(GateUnit.AllowedArchers, GateUnit.AllowedCanons);

    }

    private IEnumerator AttackTarget()
    {
        while (_targetMob.Health > 0)
        {
            StartCoroutine(ArcherShoot());
            StartCoroutine(CanonShoot());

            yield return new WaitForSeconds(Player.Instance.OwnedGateUnit[GateID].GateReloadSpeed);
        }

    }

    private IEnumerator ArcherShoot()
    {
        for (int i = 0; i < Player.Instance.OwnedGateUnit[GateID].Archers; i++)
            Instantiate(Resources.Load<GameObject>(ArrowProjectilePath), transform.position, Quaternion.identity)
               //  .GetComponent<Bullet>().Setup(_targetMob.transform, Unit.Archer.BaseDamage);
               .GetComponent<Projectile>().Fly(transform.position, _targetMob.transform.position, 1f);


        yield return new WaitForSeconds(Unit.Archer.BaseAttackSpeed);
    }
    private IEnumerator CanonShoot()
    {
        for (int i = 0; i < Player.Instance.OwnedGateUnit[GateID].Cannons; i++)
            StartCoroutine(Instantiate(Resources.Load<GameObject>(CanonballProjectilePath), transform.position, Quaternion.identity)
              .GetComponent<Projectile>().Fly2(transform.position, _targetMob.transform.position, 1f));
        yield return new WaitForSeconds(Unit.Cannon.BaseAttackSpeed);
    }

    public void OnTriggerEnter(Collider collision)
    {
        if (collision.TryGetComponent(out Mob mob))
        {
            _targetMob = mob;
            if (HealthSystem.GetHealth() < 1) return;
            StartCoroutine(AttackTarget());
        }
    }


}
