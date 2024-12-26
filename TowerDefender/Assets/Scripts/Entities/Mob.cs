using Pathfinding;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Mob : MonoBehaviour
{

    #region HealthBar Variables
    public BaseHealthBar HealthBar;
    public Transform HealthBarTransform;
    static Vector3 HealthBarScale = new Vector3(.2f, .3f, .2f);
    static Vector3 HealthBarPositionOffset = new Vector3(0, 1, 0);
    #endregion

    [Header("Status")]
    private Rigidbody2D _rigidbody;
    public int Health;
    public int Damage;
    public float Speed;
    public float AttackSpeed;
    public float AttackRange;
    public bool IsMelee;
    public bool IsStunned;
    public bool IsAttacking;

    public Gate TargetGate { get; private set; }
    public GateUnit EnemyUnit { get; private set; }
    public bool HasDied { get; private set; }
    public bool StopMoving { get; private set; }
    public Vector3 Destination { get; private set; }
    public AIPath AIPath { get; private set; }
    public Animator Animator { get; private set; }
    public AudioSource Source { get; private set; } 

    private void Awake()
    {
        AIPath = GetComponent<AIPath>();
        Animator = GetComponentInChildren<Animator>();
        AIPath.OnTargetReachedDelegate += EventOnTargetReached;
        AIPath.OnNewTargetPath += EventOnNewDestination;
        Source = transform.AddComponent<AudioSource>();
        SetupMob();
        HasDied = false;
    }


    private void EventOnTargetReached() => PlayAnimator(AnimationState.Anim.Idle);
    private void EventOnNewDestination() => PlayAnimator(StopMoving ? AnimationState.Anim.Idle : AnimationState.Anim.Walk);
    private void Start()
    {
        SetupMob();
        _rigidbody = GetComponent<Rigidbody2D>();
        Transform healthBarTransform = Instantiate(Resources.Load<GameObject>(HealthSystem.HealthBarPrefabPath),
        transform.position + HealthBarPositionOffset, Quaternion.identity, transform).transform;
        healthBarTransform.localScale = HealthBarScale;
        HealthBarTransform = healthBarTransform;
        HealthBar = HealthBarTransform.GetComponent<BaseHealthBar>().Setup(Health, HealthBarTransform);
      
        AIPath.maxSpeed = Speed;
        SetDestination(Castle.Instance.transform.position);
    }

    public void PlayAnimator(AnimationState.Anim state)
    {
        Animator.Play(state.ToString());
    }


    public void DisableMovement(bool enable)
    {
        StopMoving = enable;
        if (IsAttacking) return;
        AIPath.canMove = !enable;
        PlayAnimator(StopMoving ? AnimationState.Anim.Idle : AnimationState.Anim.Walk);
    }
    public void Stun(float seconds) => StartCoroutine(IEStunned(seconds));


    public void SetDestination(Vector3 destination)
    {
        AIPath.destination = destination;
        PlayAnimator(AnimationState.Anim.Walk);
    }
    public void TakeDamage(int damage)
    {
        HealthBar.TakeDamage(damage);
        PlayAnimator(AnimationState.Anim.Hit);
        Health = HealthBar.GetHealth();
        if (Health > 0) return;
        Die();
    }

    public void GetAggro(Gate gate)
    {
        if(gate==null)
        {
            IsAttacking = false;
            DisableMovement(false);
            return;
        }
        EnemyUnit = Player.Instance.OwnedGateUnit[gate.GateID];
        Debug.Log(IsMelee.ToString() + transform.position + gate.transform.position);
        if(Vector3.Distance(transform.position, gate.transform.position) < AttackRange)
            DisableMovement(true);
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
            
       if(HealthBar.Die())
       Destroy(HealthBarTransform.gameObject);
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
        DisableMovement(false);
    }



}
