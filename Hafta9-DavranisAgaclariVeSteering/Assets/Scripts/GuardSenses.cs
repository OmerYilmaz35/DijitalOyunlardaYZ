using UnityEngine;

/// <summary>
/// Bekçi ajanının görüş konisi, duvar kontrolü (Raycast) ve son görülen konum hafızası.
/// </summary>
public class GuardSenses : MonoBehaviour
{
    [Header("Algı Parametreleri")]
    public Transform target;
    public float viewRange = 12f;
    [Range(10f, 180f)]
    public float viewAngle = 90f;
    public LayerMask obstacleMask = ~0;
    public float memoryDuration = 5f;

    [Header("Çalışma Zamanı")]
    public bool canSeeTarget;
    public bool hasLastSeen;
    public Vector3 lastSeenPosition;
    private float lastSeenTime = -999f;

    private void Update()
    {
        canSeeTarget = CheckVision();

        if (canSeeTarget && target != null)
        {
            hasLastSeen = true;
            lastSeenPosition = target.position;
            lastSeenTime = Time.time;
        }
        else if (hasLastSeen && Time.time - lastSeenTime > memoryDuration)
        {
            hasLastSeen = false;
        }
    }

    private bool CheckVision()
    {
        if (target == null) return false;

        Vector3 eyePos = transform.position + Vector3.up * 1.2f;
        Vector3 targetPos = target.position + Vector3.up * 1.0f;
        Vector3 toTarget = targetPos - eyePos;
        float dist = toTarget.magnitude;

        if (dist > viewRange) return false;

        Vector3 flatDir = new Vector3(toTarget.x, 0f, toTarget.z).normalized;
        float angle = Vector3.Angle(transform.forward, flatDir);
        if (angle > viewAngle * 0.5f) return false;

        if (Physics.Raycast(eyePos, toTarget.normalized, out RaycastHit hit, dist, obstacleMask))
        {
            if (hit.transform != target && !hit.transform.IsChildOf(target))
                return false;
        }

        return true;
    }

    public void ClearMemory()
    {
        hasLastSeen = false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = canSeeTarget ? Color.red : Color.yellow;
        Gizmos.DrawWireSphere(transform.position, viewRange);

        Vector3 leftDir = Quaternion.Euler(0f, -viewAngle * 0.5f, 0f) * transform.forward;
        Vector3 rightDir = Quaternion.Euler(0f, viewAngle * 0.5f, 0f) * transform.forward;
        Gizmos.DrawLine(transform.position, transform.position + leftDir * viewRange);
        Gizmos.DrawLine(transform.position, transform.position + rightDir * viewRange);

        if (hasLastSeen)
        {
            Gizmos.color = Color.magenta;
            Gizmos.DrawWireSphere(lastSeenPosition, 0.5f);
        }
    }
}
