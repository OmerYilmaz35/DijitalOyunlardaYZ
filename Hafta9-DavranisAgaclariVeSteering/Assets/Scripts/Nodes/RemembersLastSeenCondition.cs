using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;

[Serializable, GeneratePropertyBag]
[Condition(name: "Remembers Last Seen", story: "[Agent] remembers last seen position", category: "Conditions/Hafta9", id: "h9_remembers_last_seen_cond")]
public partial class RemembersLastSeenCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;

    public override bool IsTrue()
    {
        if (Agent?.Value == null) return false;
        var senses = Agent.Value.GetComponent<GuardSenses>();
        return senses != null && senses.hasLastSeen;
    }
}
