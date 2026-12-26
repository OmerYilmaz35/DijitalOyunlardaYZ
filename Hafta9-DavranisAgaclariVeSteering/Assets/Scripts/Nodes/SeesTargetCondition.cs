using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;

[Serializable, GeneratePropertyBag]
[Condition(name: "Sees Target", story: "[Agent] sees target", category: "Conditions/Hafta9", id: "h9_sees_target_cond")]
public partial class SeesTargetCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;

    public override bool IsTrue()
    {
        if (Agent?.Value == null) return false;
        var senses = Agent.Value.GetComponent<GuardSenses>();
        return senses != null && senses.canSeeTarget;
    }
}
