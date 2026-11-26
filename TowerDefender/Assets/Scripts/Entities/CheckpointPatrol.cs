using UnityEngine;

// Walks a unit through fixed checkpoints (a WallMount's patrol points) in a loop,
// waiting at each one. Replaces Seeker + AILerp + Patrol on wall-mount units.
public class CheckpointPatrol : MonoBehaviour
{
    public float Speed = .6f;
    public float RotationSpeed = 10f;
    [Tooltip("Seconds to wait at each checkpoint")]
    public float Delay = 5f;
    public bool CanMove = true;

    [Header("Ground")]
    [Tooltip("Keep the unit standing on the surface below it instead of flying straight between checkpoints")]
    public bool SnapToGround = true;
    [Tooltip("Layers the unit can stand on (wall tops)")]
    public LayerMask GroundMask = ~0;
    [Tooltip("How far above/below the unit to look for ground")]
    public float GroundProbe = 2f;

    public bool IsWaiting { get; private set; }

    public event System.Action OnTargetReached;
    public event System.Action OnNewTarget;

    private Vector3[] _checkpoints;
    private int _index;
    private float _waitUntil;

    public void SetCheckpoints(Transform[] checkpoints)
    {
        if (checkpoints == null || checkpoints.Length == 0)
        {
            _checkpoints = null;
            return;
        }

        _checkpoints = new Vector3[checkpoints.Length];
        for (int i = 0; i < checkpoints.Length; i++)
            _checkpoints[i] = checkpoints[i].position;

        _index = Closest(transform.position);
        IsWaiting = false;
        SnapDown();
        OnNewTarget?.Invoke();
    }

    private void Update()
    {
        if (!CanMove || _checkpoints == null) return;

        if (IsWaiting)
        {
            if (Time.time < _waitUntil) return;
            IsWaiting = false;
            _index = (_index + 1) % _checkpoints.Length;
            OnNewTarget?.Invoke();
        }

        if (StepFlat(_checkpoints[_index], Speed * Time.deltaTime, RotationSpeed * Time.deltaTime))
        {
            IsWaiting = true;
            _waitUntil = Time.time + Delay;
            OnTargetReached?.Invoke();
        }
    }

    // Moves on the horizontal plane only; height comes from the ground below (or the
    // checkpoint's height when snapping is off). Returns true once the target is reached.
    private bool StepFlat(Vector3 target, float maxDistance, float turn)
    {
        Vector3 position = transform.position;
        Vector3 toTarget = new Vector3(target.x - position.x, 0, target.z - position.z);
        float distance = toTarget.magnitude;
        bool reached = distance <= maxDistance;

        Vector3 next = reached ? new Vector3(target.x, position.y, target.z)
                               : position + toTarget * (maxDistance / distance);
        if (!SnapToGround) next.y = Mathf.MoveTowards(position.y, target.y, maxDistance);
        transform.position = next;
        SnapDown();

        if (!reached && toTarget.sqrMagnitude > .0001f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(toTarget), turn);
        return reached;
    }

    private void SnapDown()
    {
        if (!SnapToGround) return;
        Vector3 origin = transform.position + Vector3.up * GroundProbe;
        // Triggers ignored so the unit's own range sphere (and other units') isn't treated as ground
        if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, GroundProbe * 2, GroundMask, QueryTriggerInteraction.Ignore))
            transform.position = new Vector3(transform.position.x, hit.point.y, transform.position.z);
    }

    private int Closest(Vector3 position)
    {
        int best = 0;
        float bestSqr = float.MaxValue;
        for (int i = 0; i < _checkpoints.Length; i++)
        {
            float sqr = (_checkpoints[i] - position).sqrMagnitude;
            if (sqr < bestSqr)
            {
                bestSqr = sqr;
                best = i;
            }
        }
        return best;
    }
}
