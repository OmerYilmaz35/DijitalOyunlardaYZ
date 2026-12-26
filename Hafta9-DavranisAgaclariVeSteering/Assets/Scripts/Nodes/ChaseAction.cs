using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Chase", story: "[Agent] chases [Target]", category: "Action/Hafta9", id: "h9_chase_action")]
public partial class ChaseAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<bool> UsePursuit = new BlackboardVariable<bool>(true);

    private Vehicle agentVehicle;
    private Vehicle targetVehicle;

    protected override Status OnStart()
    {
        if (Agent?.Value == null || Target?.Value == null) return Status.Failure;
        agentVehicle = Agent.Value.GetComponent<Vehicle>();
        targetVehicle = Target.Value.GetComponent<Vehicle>();
        return agentVehicle != null ? Status.Running : Status.Failure;
    }

    protected override Status OnUpdate()
    {
        if (agentVehicle == null || Target?.Value == null) return Status.Failure;

        Vector3 force = (UsePursuit?.Value == true && targetVehicle != null)
            ? SteeringBehaviors.Pursuit(agentVehicle, targetVehicle)
            : SteeringBehaviors.Seek(agentVehicle, Target.Value.transform.position);

        agentVehicle.Accumulate(force);
        return Status.Running;
    }
}
