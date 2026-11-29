using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Validate NavMesh", story: "Validate NavMesh from [AI]", category: "Action", id: "e94f470f3c3c2f0fbf8abe03f505ac88")]
public partial class ValidateNavMeshAction : Action
{
    [SerializeReference] public BlackboardVariable<GhostAIController> AI;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (AI.Value == null)
        {
            return Status.Failure;
        }

        if (AI.Value.NavMeshAgent == null)
        {
            return Status.Failure;
        }

        if (AI.Value.NavMeshAgent.isActiveAndEnabled == false)
        {
            return Status.Failure; 
        }

        if (AI.Value.NavMeshAgent.isOnNavMesh == false)
        {
            return Status.Failure;  
        }


        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

