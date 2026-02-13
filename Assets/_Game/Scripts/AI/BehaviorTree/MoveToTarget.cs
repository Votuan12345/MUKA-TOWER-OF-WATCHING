using UnityEngine;
using UnityEngine.AI;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using NHT;


public class MoveToTarget : Action
{
    public SharedFloat minSpeed = 3f;
    public SharedFloat maxSpeed = 7f;
    public AITargetController aiTargetController;
    private NavMeshAgent agent;
    private NHTCharacterAnimationManager anim;
    private int currentTargetIndex = 0;
    private float stopDistance = 1;
    public override void OnAwake()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<NHTCharacterAnimationManager>();
    }

    public override void OnStart()
    {
        if (agent == null || !agent.isOnNavMesh) return;
        if(agent.isStopped)
            agent.isStopped = false;
        agent.speed = Random.Range(minSpeed.Value, maxSpeed.Value);
        Debug.Log("IndexNow: " + currentTargetIndex);
        agent.SetDestination(aiTargetController.GetTargets(currentTargetIndex).RandomNode.transform.position);
    }

    public override TaskStatus OnUpdate()
    {
        anim.UpdateAnimation(agent.velocity, true);
        if (agent == null || !agent.enabled || !agent.isOnNavMesh)
        {
            anim.UpdateAnimation(Vector3.zero, true);
            return TaskStatus.Failure;
        }
        if (!agent.pathPending && agent.remainingDistance <= stopDistance)
        {
            anim.UpdateAnimation(Vector3.zero, true);
            if (aiTargetController.GetTargetsCount() >= currentTargetIndex+1)
            {
                currentTargetIndex++;
            }
            return TaskStatus.Success;
        }
        return TaskStatus.Running;
    }

 
}