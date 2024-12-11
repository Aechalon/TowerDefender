using UnityEngine;
using System.Collections;

public class Gate : MonoBehaviour
{
    [Header("Variables")]
    [SerializeField] private bool _largeGate;
    public bool HasHero { get; private set; }
    public Mob _targetMob { get; private set; }
    public GateUnit GateUnit { get; private set; }
    public UnitHandler Handler { get; private set; }
    public HealthSystem HealthSystem { get; private set; }
    public int Health {  get; private set; }
    [HideInInspector] public int AllowedArchers = 0;
    [HideInInspector] public int AllowedCannons = 0;

    private HealthBar _healthBar;
    private Transform _currentTargetTransform;
    private SpriteRenderer _spriteRenderer;
    private string _healthBarPrefabPath = "Prefabs/HealthBar";
    [HideInInspector] public string ArrowProjectilePath = "Prefabs/Arrow";
    [HideInInspector] public string CanonballProjectilePath = "Prefabs/CanonBall";

    public void SpawnHealthBar()
    {
        HealthSystem healthSystem = new HealthSystem(100);
        HealthSystem = healthSystem;
        Health = healthSystem.GetHealth();
        _healthBar = Instantiate(Resources.Load<GameObject>(_healthBarPrefabPath).transform,
            transform.position + new Vector3(0, 1f, 0), Quaternion.identity, transform).GetComponent<HealthBar>();
        _healthBar.Setup(healthSystem);


    }

    public void GateSetUp()
    {
        SpawnHealthBar();
        GateUnit = new GateUnit();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        
        GetComponent<SphereCollider>().radius = _largeGate ? LargeGate.GateRadius : SmallGate.GateRadius;
        AllowedCannons = _largeGate ? LargeGate.AllowedCanons : SmallGate.AllowedCanons;
        AllowedArchers = _largeGate ? LargeGate.AllowedArchers : SmallGate.AllowedArchers;
   

    }

    public void TakeDamage(int damage)
    {
        HealthSystem.Damage(damage);
        Health = HealthSystem.GetHealth();
        if (Health < 1) Die();
    }

    public void SetUnit(int[] type, Hero hero)
    {
        GateUnit.Archers = type[0];
        GateUnit.Cannons = type[1];

    }
    public int GetAvailableUnit(int type)
    {
        return type == 0 ? GateUnit.Archers : GateUnit.Cannons;
    }

    public void SetTarget(Transform targetTransform) => _currentTargetTransform = targetTransform;

    public void Die()
    {
      //  SwapSprite(HealthSystem.GetHealth());
        _healthBar.gameObject.SetActive(false);
        transform.GetComponent<Collider2D>().enabled = false;
    }

    private void Awake()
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
    public void OnMouseClick()
    {
        if (GameManager.Instance.PlayerReady) return;
        Handler.gameObject.SetActive(true);
       // Handler.SetSelectedGate(this, GateUnit.Type.ToString());
      //  Handler.SetRestriction(GateUnit.AllowedArchers, GateUnit.AllowedCanons);

    }

    private IEnumerator AttackTarget()
    {
        while (_targetMob.Health > 0)
        {
            StartCoroutine(ArcherShoot());
            StartCoroutine(CanonShoot());

            yield return new WaitForSeconds(GateUnit.GateReloadSpeed);
        }

    }

    private IEnumerator ArcherShoot()
    {
        for (int i = 0; i < GateUnit.Archers; i++)
            Instantiate(Resources.Load<GameObject>(ArrowProjectilePath), transform.position, Quaternion.identity)
                 .GetComponent<Bullet>().Setup(_targetMob.transform, Unit.Archer.BaseDamage);


        yield return new WaitForSeconds(Unit.Archer.BaseAttackSpeed);
    }
    private IEnumerator CanonShoot()
    {
        for (int i = 0; i < GateUnit.Cannons; i++)
            Instantiate(Resources.Load<GameObject>(CanonballProjectilePath), transform.position, Quaternion.identity)
                .GetComponent<Bullet>().Setup(_targetMob.transform, Unit.Cannon.BaseDamage
                );
        yield return new WaitForSeconds(Unit.Cannon.BaseAttackSpeed);
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Mob mob))
        {
            _targetMob = mob;
            if (HealthSystem.GetHealth() < 1) return;
            StartCoroutine(AttackTarget());
        }
    }


}
