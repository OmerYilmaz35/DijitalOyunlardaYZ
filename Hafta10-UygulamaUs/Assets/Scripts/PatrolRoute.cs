using UnityEngine;

/// <summary>
/// Üs devriye rotası. Waypoint dizisini döngüsel olarak yönetir.
/// </summary>
public class PatrolRoute : MonoBehaviour
{
    public Transform[] waypoints;
    public bool loop = true;

    public int Count => waypoints != null ? waypoints.Length : 0;

    public Vector3 GetWaypoint(int index)
    {
        if (Count == 0) return transform.position;
        int i = loop ? ((index % Count) + Count) % Count : Mathf.Clamp(index, 0, Count - 1);
        return waypoints[i].position;
    }

    private void OnDrawGizmos()
    {
        if (waypoints == null || waypoints.Length < 2) return;
        Gizmos.color = Color.green;
        for (int i = 0; i < waypoints.Length; i++)
        {
            if (waypoints[i] == null) continue;
            Gizmos.DrawSphere(waypoints[i].position, 0.25f);
            int next = (i + 1) % waypoints.Length;
            if ((loop || i < waypoints.Length - 1) && waypoints[next] != null)
                Gizmos.DrawLine(waypoints[i].position, waypoints[next].position);
        }
    }
}
