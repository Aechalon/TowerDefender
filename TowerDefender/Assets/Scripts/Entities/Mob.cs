using Pathfinding;
using UnityEngine;

public class Mob : MonoBehaviour
{
    static Vector3 HealthBarSizeOffset = new Vector3(.2f, .3f, .2f);
    static float HealthBarOffset = 1f;
    [Header("Status")]
    private Rigidbody2D _rigidbody;
    public int Health { get; private set; }
    public int Damage {  get; private set; }
    public float Speed { get; private set; }
    public float AttackSpeed { get; private set; }
    public float AttackRange { get; private set; }
    public bool IsMelee { get; private set; }

    private HealthBar _healthBar;
    private string _healthBarPrefabPath = "Prefabs/HealthBar";

    public HealthSystem HealthSystem { get; private set; }
    public Gate TargetGate { get; private set; }
    public GateUnit EnemyUnit { get; private set; }
    private bool _stopMoving = false;
    private Vector3 _destination;
    private AIPath _aiPath;
    private Animator _animator;

    private void Awake()
    {
        _aiPath = GetComponent<AIPath>();
        _animator = GetComponentInChildren<Animator>();
    }

    private void Start()
    {
        SetupMob(true);
        _rigidbody = GetComponent<Rigidbody2D>();
        HealthSystem healthSystem = new HealthSystem(100);
        HealthSystem = healthSystem;
        Health = healthSystem.GetHealth();
        Transform healthBarTransform = Instantiate(Resources.Load<GameObject>(_healthBarPrefabPath).transform,
            transform.position + new Vector3(0,HealthBarOffset,0) , Quaternion.identity, transform);
        _healthBar = healthBarTransform.GetComponent<HealthBar>();
        healthBarTransform.localScale = HealthBarSizeOffset;
        _healthBar.Setup(healthSystem);
        SetDestination(Castle.Instance.transform.position);
    }

    public void PlayAnimator(AIAnimatorState state)
    {
        _animator.Play(state.ToString());
    }

    public void DisableMovement(bool enable)
    {
        _stopMoving = enable;
        PlayAnimator(_stopMoving ? AIAnimatorState.Idle : AIAnimatorState.Walk);
        _aiPath.canMove = !_stopMoving;
    }

    public void SetDestination(Vector3 destination)
    {
        _aiPath.destination = destination;
        PlayAnimator(AIAnimatorState.Walk);
    }
    public void TakeDamage(Projectile projectile, int damage)
    {
        // Apply Cannon Hero Buff
        #region Cannon Hero Buff
        if (EnemyUnit == null) return;
        if (projectile == null) return;
        float cannonBuff = EnemyUnit.GateHero == Hero.GateHero.BomberHero ?
            (Hero.BomberHero.DamageBuff/Unit.Multiplier) : 0;
        float totalDamage = projectile.IsProjectileArrow() ?
            (Unit.Archer.BaseDamage) : (Unit.Cannon.BaseDamage + cannonBuff);
        #endregion
        HealthSystem.Damage(Mathf.RoundToInt(totalDamage));
        PlayAnimator(AIAnimatorState.Hit);
        Health = HealthSystem.GetHealth();
        if (Health < 1) Die();
    }

    public void GetAggro(Gate gate)
    {
        EnemyUnit = Player.Instance.OwnedGateUnit[gate.GateID];
        TargetGate = gate;
    }

    public virtual void SetupMob(bool isMelee)
    {
        IsMelee = isMelee;
        Damage = isMelee ? BaseMob.Melee.BaseDamage : BaseMob.Range.BaseDamage;
        Speed = isMelee ? BaseMob.Melee.BaseSpeed : BaseMob.Range.BaseSpeed;
        AttackSpeed = isMelee ? BaseMob.Melee.BaseAttackSpeed : BaseMob.Range.BaseAttackSpeed;
        AttackRange = isMelee ? 1 : BaseMob.Range.BaseAttackRange;
    }

    public virtual void Die()
    {
       DisableMovement(true);
       PlayAnimator(AIAnimatorState.Die); 

        if(_healthBar != null) 
       Destroy(_healthBar.gameObject);
       Destroy(gameObject, 2f);
       Destroy(this);
    }

    public enum AIAnimatorState
    {
        Idle,
        Walk,
        AttackA,
        AttackB,
        Hit,
        Die,
        Run
    }

}
