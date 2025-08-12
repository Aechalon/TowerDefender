using UnityEngine;
public class SkillHomingProjectile : MonoBehaviour
{
    [SerializeField] private float _velocity;
    private Vector3 _target;
    private Vector3 _origin;

    public void SetTarget(Vector3 target)
    {
        if (_target == null)
            Destroy(gameObject);
        _target = target;
        LifeSpan(5);
    }
    private void LateUpdate()
    {
        transform.LookAt(_target);
    }

    public void Launch(Vector3 origin)
    {
        _origin = origin;
        Rigidbody clone = GetComponent<Rigidbody>();
        Physics.gravity = Vector3.up * ProjectileData.Gravity;
        clone.linearVelocity = CalculateLaunchData(_target).initialVelocity * _velocity;
    }
    LaunchData CalculateLaunchData(Vector3 target)
    {
        float displacementY = target.y - _origin.y;
        Vector3 displacementXZ = new Vector3(target.x - _origin.x, 0, target.z - _origin.z);

        float value = (displacementY - ProjectileData.CurveHeight) / ProjectileData.Gravity;
        float clampedCurve = Mathf.Clamp(value, 0, value);

        float time = Mathf.Sqrt(-2 * ProjectileData.CurveHeight / ProjectileData.Gravity) + Mathf.Sqrt(2 * clampedCurve);
        Vector3 velocityY = Vector3.up * Mathf.Sqrt(-2f * ProjectileData.Gravity * ProjectileData.CurveHeight);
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
    public void LifeSpan(float time) => Destroy(gameObject, time);

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Mob mob))
        {
            float totalDamage = Hero.ArcherHero.SkillDamage;
            mob.TakeDamage(Mathf.RoundToInt(totalDamage), true);
            Destroy(gameObject);
        }
    }
}
