using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Go To Last Seen", story: "[Agent] goes to last seen position", category: "Action/Hafta9", id: "h9_goto_last_seen_action")]
public partial class GoToLastSeenAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    private Vehicle vehicle;
    private GuardSenses senses;

    protected override Status OnStart()
    {
        if (Agent?.Value == null) return Status.Failure;
        vehicle = Agent.Value.GetComponent<Vehicle>();
        senses = Agent.Value.GetComponent<GuardSenses>();
        return (vehicle != null && senses != null && senses.hasLastSeen) ? Status.Running : Status.Failure;
    }

    protected override Status OnUpdate()
    {
        if (vehicle == null || senses == null || !senses.hasLastSeen)
            return Status.Failure;

        float dist = Vector3.Distance(vehicle.transform.position, senses.lastSeenPosition);
        if (dist <= 0.6f)
        {
            senses.ClearMemory();
            return Status.Success;
        }

        Vector3 force = SteeringBehaviors.Arrive(vehicle, senses.lastSeenPosition);
        vehicle.Accumulate(force);
        return Status.Running;
    }
}
