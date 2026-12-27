using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;

[Serializable, GeneratePropertyBag]
[Condition(name: "Has Last Seen", story: "[Agent] has last seen target", category: "Conditions/Hafta10", id: "h10_has_last_seen")]
public partial class HasLastSeenCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;

    public override bool IsTrue()
    {
        if (Agent?.Value == null) return false;
        var v = Agent.Value.GetComponent<Vision>();
        return v != null && v.HasLastSeen;
    }
}
