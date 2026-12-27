using UnityEngine;

/// <summary>
/// Üs içindeki kaçak (Runaway) ajanı: tehdit yaklaştığında Evade/Flee ile kaçar, güvendeyken Wander yapar.
/// </summary>
[RequireComponent(typeof(Vehicle))]
public class Runaway : MonoBehaviour
{
    public Transform threat;
    public float panicDistance = 8f;

    private Vehicle vehicle;
    private Vehicle threatVehicle;
    private float wanderAngle;

    private void Awake()
    {
        vehicle = GetComponent<Vehicle>();
        if (threat != null) threatVehicle = threat.GetComponent<Vehicle>();
    }

    private void Update()
    {
        if (threat != null && Vector3.Distance(transform.position, threat.position) < panicDistance)
        {
            Vector3 fleeForce = threatVehicle != null
                ? SteeringBehaviors.Evade(vehicle, threatVehicle, panicDistance)
                : SteeringBehaviors.Flee(vehicle, threat.position, panicDistance);
            vehicle.Accumulate(fleeForce);
        }
        else
        {
            vehicle.Accumulate(SteeringBehaviors.Wander(vehicle, ref wanderAngle));
        }
    }
}
