using UnityEngine;
using System.Collections;

public class Projectile : MonoBehaviour
{
    public Vector3 TargetOffset;
    public Vector3 Target;
    public float DistanceHit = 1;
    public Mob TargetMob;
    public Entity ProjectileStats { get; private set; }
    public Vector3 Origin { get; private set; }
    public Rigidbody Body { get; private set; }
    public float Damage { get; private set; }
    public float Duration { get; private set; }
    public bool Critical { get; private set; }
    public bool IsLive { get; private set; }
    public bool IsLinear;

    private Coroutine LifeSpanCoroutine;

    public void SetTargetMob(Mob targetMob) => TargetMob = targetMob;

    public void SetTarget(Vector3 target, bool useOrigin)
    {
        Target = target + TargetOffset;
        IsLive = true;
        if (!useOrigin) return;
        transform.position = Origin;
    }

    public void SetStat(Entity stats, float duration)
    {
        ProjectileStats = stats;
        Duration = duration;
    }

    public void SetDamage(float damage, bool critical)
    {
        Damage = damage;
        Critical = critical;
    }

    private void Awake()
    {
        Body = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        LifeSpan(4);
    }

    private void OnDisable()
    {
        if (LifeSpanCoroutine != null)
        {
            StopCoroutine(LifeSpanCoroutine);
            LifeSpanCoroutine = null;
        }
    }

    public void LifeSpan(float time)
    {
        if (LifeSpanCoroutine != null)
        {
            StopCoroutine(LifeSpanCoroutine);
        }
        LifeSpanCoroutine = StartCoroutine(IELifeSpan(time));
    }

    private IEnumerator IELifeSpan(float time)
    {
        try
        {
            yield return new WaitForSeconds(time);
            transform.position = Origin;
        }
        finally
        {
            LifeSpanCoroutine = null;
        }
    }

    public virtual void Update()
    {
        if (TargetMob == null) return;
        if (!IsLinear) return;
        if (Vector3.Distance(transform.position, Target) < DistanceHit)
        {
            TargetMob.TakeDamage(Mathf.RoundToInt(Damage), Critical);
            SetLiveProjectile(false);
        }
        transform.position = Vector3.MoveTowards(transform.position, Target, ProjectileData.ProjectileSpeed * Time.deltaTime);
        transform.LookAt(Target);
    }

    public void SetOrigin(Vector3 origin)
    {
        Origin = origin;
        transform.position = Origin;
        SetLiveProjectile(true);
    }

    public void Launch(Vector3 origin)
    {
        SetOrigin(origin);
        Rigidbody clone = GetComponent<Rigidbody>();
        Physics.gravity = Vector3.up * ProjectileData.Gravity;
        clone.linearVelocity = CalculateLaunchData(Target).initialVelocity;
    }

    LaunchData CalculateLaunchData(Vector3 target)
    {
        float displacementY = target.y - Origin.y;
        Vector3 displacementXZ = new Vector3(target.x - Origin.x, 0, target.z - Origin.z);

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

    public void SetLiveProjectile(bool state)
    {
        gameObject.SetActive(state);
        Body.constraints = state ?
            RigidbodyConstraints.None : RigidbodyConstraints.FreezeAll;
        IsLive = state;
        
        if (!state && LifeSpanCoroutine != null)
        {
            StopCoroutine(LifeSpanCoroutine);
            LifeSpanCoroutine = null;
        }
    }

    public virtual void OnTriggerEnter(Collider other) { }

    public virtual void OnCollisionEnter(Collision collision)
    {
        if (IsLinear) return;
        if (collision.transform.TryGetComponent(out Mob mob))
            mob.TakeDamage(Mathf.RoundToInt(Damage), Critical);
    
        SetLiveProjectile(false);
    }
}