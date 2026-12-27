using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;

[Serializable, GeneratePropertyBag]
[Condition(name: "Can See", story: "[Agent] can see target", category: "Conditions/Hafta10", id: "h10_can_see")]
public partial class CanSeeCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;

    public override bool IsTrue()
    {
        if (Agent?.Value == null) return false;
        var v = Agent.Value.GetComponent<Vision>();
        return v != null && v.CanSee;
    }
}
