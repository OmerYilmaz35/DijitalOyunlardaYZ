using UnityEngine;

/// <summary>
/// Üs bekçisi için görüş konisi, Raycast engel kontrolü ve son görülen konum kaydı.
/// </summary>
public class Vision : MonoBehaviour
{
    public Transform target;
    public float viewRange = 12f;
    [Range(15f, 180f)]
    public float viewAngle = 80f;
    public LayerMask obstacleMask = ~0;
    public float memorySeconds = 6f;

    public bool CanSee { get; private set; }
    public bool HasLastSeen { get; private set; }
    public Vector3 LastSeenPos { get; private set; }
    private float lastSeenTime = -999f;

    private void Update()
    {
        CanSee = EvaluateVision();
        if (CanSee && target != null)
        {
            HasLastSeen = true;
            LastSeenPos = target.position;
            lastSeenTime = Time.time;
        }
        else if (HasLastSeen && Time.time - lastSeenTime > memorySeconds)
        {
            HasLastSeen = false;
        }
    }

    private bool EvaluateVision()
    {
        if (target == null) return false;
        Vector3 origin = transform.position + Vector3.up * 1.2f;
        Vector3 dest = target.position + Vector3.up * 1.0f;
        Vector3 dir = dest - origin;
        float dist = dir.magnitude;
        if (dist > viewRange) return false;

        Vector3 flatDir = new Vector3(dir.x, 0f, dir.z).normalized;
        if (Vector3.Angle(transform.forward, flatDir) > viewAngle * 0.5f) return false;

        if (Physics.Raycast(origin, dir.normalized, out RaycastHit hit, dist, obstacleMask))
        {
            if (hit.transform != target && !hit.transform.IsChildOf(target))
                return false;
        }
        return true;
    }

    public void ClearLastSeen() => HasLastSeen = false;
}
