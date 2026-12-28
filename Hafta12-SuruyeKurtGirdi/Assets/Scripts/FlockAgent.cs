using UnityEngine;

/// <summary>
/// Boids sürü ajanı (Separation, Alignment, Cohesion) + Oyuncudan ve Kurttan Flee.
/// </summary>
[RequireComponent(typeof(Vehicle))]
public class FlockAgent : MonoBehaviour
{
    public FlockManager manager;
    public float playerPanicDistance = 5f;
    public float wolfPanicDistance = 4f;

    private Vehicle vehicle;

    private void Awake()
    {
        vehicle = GetComponent<Vehicle>();
    }

    private void Update()
    {
        if (manager == null) return;

        Vector3 separation = Vector3.zero;
        Vector3 alignment = Vector3.zero;
        Vector3 cohesionCenter = Vector3.zero;
        int neighborCount = 0;

        foreach (var other in manager.Sheep)
        {
            if (other == null || other == vehicle || !other.gameObject.activeInHierarchy) continue;

            Vector3 diff = transform.position - other.transform.position;
            diff.y = 0f;
            float dist = diff.magnitude;

            if (dist > 0.001f && dist < manager.neighborRadius)
            {
                neighborCount++;
                alignment += other.velocity;
                cohesionCenter += other.transform.position;

                if (dist < manager.separationRadius)
                    separation += diff.normalized / dist;
            }
        }

        if (neighborCount > 0)
        {
            alignment = (alignment / neighborCount).normalized * vehicle.maxSpeed - vehicle.velocity;
            Vector3 avgPos = cohesionCenter / neighborCount;
            Vector3 cohesion = SteeringBehaviors.Seek(vehicle, avgPos);

            vehicle.Accumulate(separation * manager.separationWeight);
            vehicle.Accumulate(alignment * manager.alignmentWeight);
            vehicle.Accumulate(cohesion * manager.cohesionWeight);
        }

        if (manager.player != null)
        {
            Vector3 fleePlayer = SteeringBehaviors.Flee(vehicle, manager.player.position, playerPanicDistance);
            vehicle.Accumulate(fleePlayer * manager.playerFleeWeight);
        }

        if (manager.wolf != null)
        {
            Vector3 fleeWolf = SteeringBehaviors.Flee(vehicle, manager.wolf.position, wolfPanicDistance);
            vehicle.Accumulate(fleeWolf * manager.wolfFleeWeight);
        }
    }
}
