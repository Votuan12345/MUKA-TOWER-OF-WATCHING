using UnityEngine;
using UnityEngine.AI;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using NHT;

[TaskDescription("Moves the NavMeshAgent toward the current target from the target list at a random speed and returns Success when the destination is reached.")]
public class MoveToTarget : Action
{
    public SharedFloat minSpeed = 3f;
    public SharedFloat maxSpeed = 7f;
    public AITargetController aiTargetController;
    private NavMeshAgent agent;
    private NHTCharacterAnimationManager anim;
    private AIEntity aiEntity; //
    private int currentTargetIndex = 0;
    private float stopDistance = 1;
    public override void OnAwake()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<NHTCharacterAnimationManager>();
        
        //
        aiEntity = GetComponent<AIEntity>();
    }

    public override void OnStart()
    {
        if (agent == null || !agent.isOnNavMesh) return;
        if(agent.isStopped)
            agent.isStopped = false;
        agent.speed = Random.Range(minSpeed.Value, maxSpeed.Value); 
        Debug.Log("Moving to target: " + currentTargetIndex);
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
                
                // 
                aiEntity.CurrentIndexTarget = currentTargetIndex;
            }
            return TaskStatus.Success;
        }
        return TaskStatus.Running;
    }

 
}