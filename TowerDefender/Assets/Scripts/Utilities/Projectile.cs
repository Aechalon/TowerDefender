using UnityEngine;


public class Projectile : MonoBehaviour
{
    private Transform _target;
    private Vector3 _origin;
    public Gate GateOrigin { get; private set; }
    public float Damage { get; private set; }
    public bool IsArrow;

    public void SetTarget(Transform target, Gate gateOrigin)
    {
        _target = target;
        GateOrigin = gateOrigin;
    }
    private void Awake()
    {
        if (IsArrow) return;
        if(_target == null) return;
        Destroy(this, 2);
    }

    private void Update()
    {
        if (_target == null)
            Destroy(gameObject);
        if (!IsArrow || _target == null) return;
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
        if(other.TryGetComponent(out Mob mob))
        {
            #region Bomber Hero Buff
            int archerUpgrade = Player.Instance.GetUnitLevel(UnitLevelType.ArcherDamage);
            float totalDamage = Unit.Archer.BaseDamage * archerUpgrade;
            if (GateOrigin != null)
            {
                GateUnit unitOrigin = Player.Instance.OwnedGateUnit[GateOrigin.GateID];
                float bomberBuff = unitOrigin.GateHero == Hero.GateHero.BomberHero ?
                    (Hero.BomberHero.DamageBuff / Unit.Multiplier) : 0;
                int cannonUpgrade = Player.Instance.GetUnitLevel(UnitLevelType.CannonDamage);
                totalDamage = IsArrow ?
                    (Unit.Archer.BaseDamage * archerUpgrade) : ((Unit.Cannon.BaseDamage * cannonUpgrade) + bomberBuff);
            }

            #endregion
            mob.TakeDamage(Mathf.RoundToInt(totalDamage));
            Destroy(gameObject);
        }
    }


}