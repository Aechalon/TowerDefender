using UnityEngine;

// Moves a mob in straight lines along a baked MobPathManager route, or to a single
// point. Replaces Seeker + AILerp on mobs; no pathfinding happens at runtime.
public class MobMovement : MonoBehaviour
{
    public float Speed = 1f;
    public float RotationSpeed = 10f;
    public bool CanMove = true;

    public bool ReachedEnd { get; private set; } = true;
    public Vector3 Destination => _route != null && _route.Length > 0 ? _route[_route.Length - 1] : transform.position;

    private Vector3[] _route;
    private int _index;
    private readonly Vector3[] _singlePoint = new Vector3[1];

    // Joins the route at the waypoint after the segment closest to the current position,
    // so a mob resuming after a fight doesn't walk back to the start
    public void FollowRoute(Vector3[] route)
    {
        if (route == null || route.Length == 0)
        {
            Stop();
            return;
        }
        _route = route;
        _index = route.Length == 1 ? 0 : ClosestSegment(route, transform.position) + 1;
        ReachedEnd = false;
    }

    public void MoveTo(Vector3 point)
    {
        _singlePoint[0] = point;
        _route = _singlePoint;
        _index = 0;
        ReachedEnd = false;
    }

    public void Stop()
    {
        _route = null;
        ReachedEnd = true;
    }

    private void OnDisable() => Stop();

    private void Update()
    {
        if (!CanMove || ReachedEnd) return;

        if (Step(transform, _route[_index], Speed * Time.deltaTime, RotationSpeed * Time.deltaTime))
        {
            _index++;
            ReachedEnd = _index >= _route.Length;
        }
    }

    // Moves toward target by at most maxDistance and turns to face the direction of travel.
    // Returns true once the target is reached.
    public static bool Step(Transform mover, Vector3 target, float maxDistance, float turn)
    {
        Vector3 position = mover.position;
        Vector3 toTarget = target - position;
        float distance = toTarget.magnitude;
        if (distance <= maxDistance)
        {
            mover.position = target;
            return true;
        }

        mover.position = position + toTarget * (maxDistance / distance);
        Vector3 facing = new Vector3(toTarget.x, 0, toTarget.z);
        if (facing.sqrMagnitude > .0001f)
            mover.rotation = Quaternion.Slerp(mover.rotation, Quaternion.LookRotation(facing), turn);
        return false;
    }

    private static int ClosestSegment(Vector3[] route, Vector3 position)
    {
        int best = 0;
        float bestSqr = float.MaxValue;
        for (int i = 0; i < route.Length - 1; i++)
        {
            Vector3 a = route[i];
            Vector3 ab = route[i + 1] - a;
            float t = ab.sqrMagnitude > 0 ? Mathf.Clamp01(Vector3.Dot(position - a, ab) / ab.sqrMagnitude) : 0;
            float sqr = (position - (a + ab * t)).sqrMagnitude;
            if (sqr < bestSqr)
            {
                bestSqr = sqr;
                best = i;
            }
        }
        return best;
    }
}
