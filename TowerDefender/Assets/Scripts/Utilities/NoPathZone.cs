using UnityEngine;

// A box mob routes must never enter when MobPathManager bakes paths, e.g. walkable gaps
// behind the castle walls. The box is this transform's unit cube: move, rotate and scale
// it to fit. Every NoPathZone in the scene is used, so duplicating one (Ctrl+D) just works.
// Editor-only in effect: it has no collider and does nothing at runtime.
public class NoPathZone : MonoBehaviour
{
    public bool Contains(Vector3 point)
    {
        Vector3 local = transform.InverseTransformPoint(point);
        return Mathf.Abs(local.x) <= .5f && Mathf.Abs(local.y) <= .5f && Mathf.Abs(local.z) <= .5f;
    }

    private void OnDrawGizmos()
    {
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = new Color(1, 0, 0, .15f);
        Gizmos.DrawCube(Vector3.zero, Vector3.one);
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(Vector3.zero, Vector3.one);
        Gizmos.matrix = Matrix4x4.identity;
    }
}
