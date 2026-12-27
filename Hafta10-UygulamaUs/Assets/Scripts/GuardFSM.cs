using UnityEngine;

/// <summary>
/// Hafta 10 Üs Bekçisi — Klasik 3 durumlu FSM (Patrol, Chase, Search) karşılaştırma referansı.
/// </summary>
[RequireComponent(typeof(Vehicle), typeof(Vision))]
public class GuardFSM : MonoBehaviour
{
    public enum State { Patrol, Chase, Search }

    public PatrolRoute route;
    public float arriveThreshold = 0.8f;
    public float searchDuration = 3f;
    public TextMesh statusLabel;

    public State currentState = State.Patrol;
    private Vehicle vehicle;
    private Vision vision;
    private int wpIndex;
    private float searchTimer;

    private void Awake()
    {
        vehicle = GetComponent<Vehicle>();
        vision = GetComponent<Vision>();
    }

    private void Update()
    {
        if (vision.CanSee)
        {
            currentState = State.Chase;
            searchTimer = 0f;
        }

        switch (currentState)
        {
            case State.Patrol:
                DoPatrol();
                break;
            case State.Chase:
                DoChase();
                break;
            case State.Search:
                DoSearch();
                break;
        }

        if (statusLabel != null)
            statusLabel.text = currentState.ToString();
    }

    private void DoPatrol()
    {
        if (route == null || route.Count == 0) return;
        Vector3 wp = route.GetWaypoint(wpIndex);
        if (Vector3.Distance(transform.position, wp) <= arriveThreshold)
            wpIndex = (wpIndex + 1) % route.Count;

        vehicle.Accumulate(SteeringBehaviors.Seek(vehicle, wp));
    }

    private void DoChase()
    {
        if (!vision.CanSee)
        {
            currentState = vision.HasLastSeen ? State.Search : State.Patrol;
            searchTimer = 0f;
            return;
        }

        var targetVehicle = vision.target != null ? vision.target.GetComponent<Vehicle>() : null;
        Vector3 force = targetVehicle != null
            ? SteeringBehaviors.Pursuit(vehicle, targetVehicle)
            : SteeringBehaviors.Seek(vehicle, vision.target.position);
        vehicle.Accumulate(force);
    }

    private void DoSearch()
    {
        if (!vision.HasLastSeen)
        {
            currentState = State.Patrol;
            return;
        }

        float dist = Vector3.Distance(transform.position, vision.LastSeenPos);
        if (dist > arriveThreshold)
        {
            vehicle.Accumulate(SteeringBehaviors.Arrive(vehicle, vision.LastSeenPos));
        }
        else
        {
            searchTimer += Time.deltaTime;
            transform.Rotate(Vector3.up, 90f * Time.deltaTime);
            if (searchTimer >= searchDuration)
            {
                vision.ClearLastSeen();
                currentState = State.Patrol;
            }
        }
    }
}
