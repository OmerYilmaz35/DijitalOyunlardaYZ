using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Search", story: "[Agent] searches last seen position", category: "Action/Hafta10", id: "h10_search_action")]
public partial class SearchAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<float> SearchDuration = new BlackboardVariable<float>(3f);

    private Vehicle vehicle;
    private Vision vision;
    private float timer;

    protected override Status OnStart()
    {
        if (Agent?.Value == null) return Status.Failure;
        vehicle = Agent.Value.GetComponent<Vehicle>();
        vision = Agent.Value.GetComponent<Vision>();
        timer = 0f;
        return (vehicle != null && vision != null && vision.HasLastSeen) ? Status.Running : Status.Failure;
    }

    protected override Status OnUpdate()
    {
        if (vehicle == null || vision == null || !vision.HasLastSeen) return Status.Failure;

        float dist = Vector3.Distance(vehicle.transform.position, vision.LastSeenPos);
        if (dist > 0.8f)
        {
            vehicle.Accumulate(SteeringBehaviors.Arrive(vehicle, vision.LastSeenPos));
            return Status.Running;
        }

        timer += Time.deltaTime;
        vehicle.transform.Rotate(Vector3.up, 90f * Time.deltaTime);
        if (timer >= (SearchDuration?.Value ?? 3f))
        {
            vision.ClearLastSeen();
            return Status.Success;
        }
        return Status.Running;
    }
}
