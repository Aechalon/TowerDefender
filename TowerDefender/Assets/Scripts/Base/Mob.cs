using Pathfinding;
using UnityEngine;

public class Mob : MonoBehaviour
{
    static Vector3 HealthBarSizeOffset = new Vector3(.1f, .1f, .1f);
    static float HealthBarOffset = 1f;
    [Header("Status")]
    private Rigidbody2D _rigidbody;
    public int Health { get; private set; }
    public int Damage = 20;
    public float Speed = .2f;
    public float AttackSpeed = 3f;

    private HealthBar _healthBar;
    private string _healthBarPrefabPath = "Prefabs/HealthBar";

    public HealthSystem HealthSystem { get; private set; }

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
        _rigidbody = GetComponent<Rigidbody2D>();
        HealthSystem healthSystem = new HealthSystem(100);
        HealthSystem = healthSystem;
        Health = healthSystem.GetHealth();
        Transform healthBarTransform = Instantiate(Resources.Load<GameObject>(_healthBarPrefabPath).transform,
            transform.position + new Vector3(0,HealthBarOffset,0) , Quaternion.identity);
        _healthBar = healthBarTransform.GetComponent<HealthBar>();
        healthBarTransform.localScale = HealthBarSizeOffset;
        _healthBar.Setup(healthSystem);
        
        SetDestination(Castle.Instance.transform.position);
    }

    private void LateUpdate()
    {
        if (_healthBar == null) return;
        if(_healthBar.transform.position != new Vector3(transform.position.x, HealthBarOffset, transform.position.z))
        _healthBar.transform.position = new Vector3(
            transform.position.x,
            HealthBarOffset,
            transform.position.z
            );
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

    public void TakeDamage(int damage)
    {
        HealthSystem.Damage(damage);
        PlayAnimator(AIAnimatorState.Hit);
        Health = HealthSystem.GetHealth();
        if (Health < 1) Die();
    }


    private void Die()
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
