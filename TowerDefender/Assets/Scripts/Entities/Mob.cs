using Pathfinding;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Mob : MonoBehaviour
{
  
    static Vector3 HealthBarSizeOffset = new Vector3(.2f, .3f, .2f);
    static float HealthBarOffset = 1f;
    [Header("Status")]
    private Rigidbody2D _rigidbody;
    [HideInInspector] public int Health;
    [HideInInspector] public int Damage;
    [HideInInspector] public float Speed;
    [HideInInspector] public float AttackSpeed;
    [HideInInspector] public float AttackRange;
    [HideInInspector] public bool IsMelee;
    [HideInInspector] public bool IsStunned;
    [HideInInspector] public bool IsAttacking;
    private HealthBar _healthBar;

    public HealthSystem HealthSystem { get; private set; }
    public Gate TargetGate { get; private set; }
    public GateUnit EnemyUnit { get; private set; }
    public bool HasDied { get; private set; }
    private bool _stopMoving = false;
    private Vector3 _destination;
    private AIPath _aiPath;
    private Animator _animator;
    private AudioSource _audioSource;

    private void Awake()
    {
        _aiPath = GetComponent<AIPath>();
        _animator = GetComponentInChildren<Animator>();
        _aiPath.OnTargetReachedDelegate += EventOnTargetReached;
        _aiPath.OnNewTargetPath += EventOnNewDestination;
        _audioSource = transform.AddComponent<AudioSource>();
   
        HasDied = false;
    }


    private void EventOnTargetReached() => PlayAnimator(AnimationState.Anim.Idle);
    private void EventOnNewDestination() => PlayAnimator(_stopMoving ? AnimationState.Anim.Idle : AnimationState.Anim.Walk);
    private void Start()
    {
        SetupMob();
        _rigidbody = GetComponent<Rigidbody2D>();
        HealthSystem healthSystem = new HealthSystem(Health);
        HealthSystem = healthSystem;
        Health = healthSystem.GetHealth();
        Transform healthBarTransform = Instantiate(Resources.Load<GameObject>(BaseHealthSystem.HealthBarPrefabPath).transform,
            transform.position + new Vector3(0,HealthBarOffset,0) , Quaternion.identity, transform);
        _healthBar = healthBarTransform.GetComponent<HealthBar>();
        healthBarTransform.localScale = HealthBarSizeOffset;
        _healthBar.Setup(healthSystem);

        _aiPath.maxSpeed = Speed;
        GetComponent<SphereCollider>().radius = AttackRange;

        SetDestination(Castle.Instance.transform.position);
    }

    public void PlayAnimator(AnimationState.Anim state)
    {
        _animator.Play(state.ToString());

    }

    public void DisableMovement(bool enable)
    {
        _stopMoving = enable;
        if (IsAttacking) return;
        _aiPath.canMove = !enable;
        PlayAnimator(_stopMoving ? AnimationState.Anim.Idle : AnimationState.Anim.Walk);
    }
    public void Stunned(float seconds) => StartCoroutine(IEStunned(seconds));


    public void SetDestination(Vector3 destination)
    {
        _aiPath.destination = destination;
        PlayAnimator(AnimationState.Anim.Walk);
    }
    public void TakeDamage(int damage)
    { 
        HealthSystem.Damage(Mathf.RoundToInt(damage));
        PlayAnimator(AnimationState.Anim.Hit);
        Health = HealthSystem.GetHealth();
        if (Health < 1) Die();
    }

    public void GetAggro(Gate gate)
    {
        if(gate==null) return;
        EnemyUnit = Player.Instance.OwnedGateUnit[gate.GateID];
        TargetGate = gate;
    }

    public virtual void SetupMob(){}

    public virtual void Die()
    {
        if (HasDied) return;
        HasDied = true;

       DisableMovement(true);
       PlayAnimator(AnimationState.Anim.Die);
        LevelManager.Instance.MobsKilled += 1;
        if (TargetGate != null)
            TargetGate.ReleaseFromPool(this);
        if (_healthBar != null) 
       Destroy(_healthBar.gameObject);
       Destroy(gameObject, 2f);
       Destroy(this);
    }

    private IEnumerator IEStunned(float seconds)
    {
        DisableMovement(true);
        IsStunned = true;
        PlayAnimator(AnimationState.Anim.Stunned);
        yield return new WaitForSeconds(seconds);
        IsStunned = false;
        if (TargetGate != null)
        {
            GetAggro(TargetGate);
            DisableMovement(false);        
            yield break;
        }
        DisableMovement(false);
    }



}
