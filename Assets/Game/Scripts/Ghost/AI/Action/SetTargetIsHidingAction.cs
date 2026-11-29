using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Set Target Is Hiding", story: "Set [TargetIsHiding] from [AI]", category: "Action", id: "9ce05547334298d24263f54b7449324d")]
public partial class SetTargetIsHidingAction : Action
{
    [SerializeReference] public BlackboardVariable<bool> TargetIsHiding;
    [SerializeReference] public BlackboardVariable<GhostAIController> AI;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if(AI.Value == null && AI.Value.Target == null)
        {
            return Status.Failure;
        }

        TargetIsHiding.Value = AI.Value.Target.IsHiding;

        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

