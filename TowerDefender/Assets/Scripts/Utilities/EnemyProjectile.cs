using UnityEngine;


public class EnemyProjectile : MonoBehaviour
{
    private Transform _target;
    private Vector3 _origin;
    public float Damage { get; private set; }
    public bool IsLinear;

    public void SetTarget(Transform target, float damage)
    {
        _target = target;
        Damage = damage;
    }
    private void Awake()
    {
        if (IsLinear) return;
        if(_target == null) return;
        Destroy(this, 3);
    }

    private void Update()
    {
        if (_target == null)
            Destroy(gameObject);
        if (!IsLinear || _target == null) return;
      //  if (transform.position == Vector3.zero) return;
        transform.forward = _target.position - transform.position;
        transform.position = Vector3.MoveTowards(transform.position, _target.position, ProjectileData.ProjectileSpeed * Time.deltaTime);
    }
    public void Launch(Transform origin)
    {
        _origin = origin.position;
        Rigidbody clone = GetComponent<Rigidbody>();
        Physics.gravity = Vector3.up * ProjectileData.Gravity;
        clone.linearVelocity = CalculateLaunchData(_target).initialVelocity;
    }
    LaunchData CalculateLaunchData(Transform target)
    {
        float displacementY = target.position.y - _origin.y;
        Vector3 displacementXZ = new Vector3(target.position.x - _origin.x, 0, target.position.z - _origin.z);

        float value = (displacementY - ProjectileData.CurveHeight) / ProjectileData.Gravity;
        float clampedCurve = Mathf.Clamp(value, 0, value);

        float time = Mathf.Sqrt(-2 * ProjectileData.CurveHeight / ProjectileData.Gravity) + Mathf.Sqrt(2 * clampedCurve);
        Vector3 velocityY = Vector3.up * Mathf.Sqrt(-1f * ProjectileData.Gravity * ProjectileData.CurveHeight);
        Vector3 velocityXZ = displacementXZ / time;

        return new LaunchData(velocityXZ + velocityY * -Mathf.Sign(ProjectileData.Gravity), time);
    }

    struct LaunchData
    {
        public readonly Vector3 initialVelocity;
        public readonly float timeToTarget;
        public LaunchData(Vector3 initialVelocity, float timeToTarget)
        {
            this.initialVelocity = initialVelocity;
            this.timeToTarget = timeToTarget;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.TryGetComponent(out Gate gate))
        {
            gate.TakeDamage(Mathf.RoundToInt(Damage));
            Destroy(gameObject);
        }
    }


}