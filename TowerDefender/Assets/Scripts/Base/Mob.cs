using Pathfinding;
using UnityEngine;

public class Mob : MonoBehaviour
{
    [Header("Status")]
    private Rigidbody2D _rigidbody;
    public int Health { get; private set; }
    public int Damage = 20;
    public float Speed = .2f;
    public float AttackSpeed = 3f;
    public float HealthBarOffset = 1f;

    private HealthBar _healthBar;
    private string _healthBarPrefabPath = "Prefabs/HealthBar";

    public HealthSystem HealthSystem { get; private set; }

    private bool _stopMoving = false;
    private Vector3 _destination;
    private AIPath ai;

    private void Awake()
    {
        ai = GetComponent<AIPath>();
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
        _healthBar.Setup(healthSystem);
        
        SetDestination(Castle.Instance.transform.position);
    }

    private void LateUpdate()
    {
        _healthBar.transform.position = new Vector3(
            transform.position.x,
            HealthBarOffset,
            transform.position.z
            );
    }

    public void DisableMovement(bool enable)
    {
        _stopMoving = enable;
        ai.canMove = enable;
    }

    public void SetDestination(Vector3 destination)
    {
        ai.destination = destination;
    }

    public void TakeDamage(int damage)
    {
        HealthSystem.Damage(damage);
        Health = HealthSystem.GetHealth();
        if (Health < 1) Die();
    }


    private void Die()
    {
       Destroy(_healthBar.gameObject);
       Destroy(gameObject);
    }


    private void OnTriggerEnter(Collider collision)
    {
        if(collision.TryGetComponent(out Gate gate))
        {
            DisableMovement(false);
        }
    }


}
