using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Say", story: "[Agent] says [Message]", category: "Action/Hafta9", id: "h9_say_action")]
public partial class SayAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<string> Message;

    protected override Status OnStart()
    {
        if (Agent?.Value != null)
        {
            var tm = Agent.Value.GetComponentInChildren<TextMesh>();
            if (tm != null) tm.text = Message?.Value ?? "";
        }
        Debug.Log($"[BT] {Agent?.Value?.name}: {Message?.Value}");
        return Status.Success;
    }
}
