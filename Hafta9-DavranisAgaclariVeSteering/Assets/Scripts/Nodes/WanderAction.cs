using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Wander", story: "[Agent] wanders around", category: "Action/Hafta9", id: "h9_wander_action")]
public partial class WanderAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    private Vehicle vehicle;
    private float wanderAngle;

    protected override Status OnStart()
    {
        if (Agent?.Value == null) return Status.Failure;
        vehicle = Agent.Value.GetComponent<Vehicle>();
        return vehicle != null ? Status.Running : Status.Failure;
    }

    protected override Status OnUpdate()
    {
        if (vehicle == null) return Status.Failure;
        Vector3 force = SteeringBehaviors.Wander(vehicle, ref wanderAngle);
        vehicle.Accumulate(force);
        return Status.Running;
    }
}
