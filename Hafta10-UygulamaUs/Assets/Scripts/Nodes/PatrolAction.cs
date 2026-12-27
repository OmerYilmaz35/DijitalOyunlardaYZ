using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Patrol", story: "[Agent] patrols [Route]", category: "Action/Hafta10", id: "h10_patrol_action")]
public partial class PatrolAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<PatrolRoute> Route;

    private Vehicle vehicle;
    private int wpIndex;

    protected override Status OnStart()
    {
        if (Agent?.Value == null || Route?.Value == null || Route.Value.Count == 0)
            return Status.Failure;
        vehicle = Agent.Value.GetComponent<Vehicle>();
        return vehicle != null ? Status.Running : Status.Failure;
    }

    protected override Status OnUpdate()
    {
        if (vehicle == null || Route?.Value == null) return Status.Failure;
        Vector3 wp = Route.Value.GetWaypoint(wpIndex);
        if (Vector3.Distance(vehicle.transform.position, wp) <= 0.8f)
            wpIndex = (wpIndex + 1) % Route.Value.Count;

        vehicle.Accumulate(SteeringBehaviors.Seek(vehicle, wp));
        return Status.Running;
    }
}
