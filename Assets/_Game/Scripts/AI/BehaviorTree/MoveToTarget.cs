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
    public NavMeshAgent agent;
    public NHTCharacterAnimationManager anim;
    public AIEntity aiEntity; //
    private float stopDistance = 1;
    
    private Vector3 currentTargetPosition = Vector3.zero;
    private float timer;
    private float checkPathTimer = Time.deltaTime;
    
    public override void OnAwake()
    {
        if(agent == null) agent = GetComponent<NavMeshAgent>();
        if(anim == null) anim = GetComponent<NHTCharacterAnimationManager>();
        
        //
        if(aiEntity == null) aiEntity = GetComponent<AIEntity>();
        if(aiTargetController == null)
            aiTargetController = aiEntity.AITargetController;
    }

    public override void OnStart()
    {
        if (agent == null || !agent.isOnNavMesh) return;
        if(agent.isStopped)
            agent.isStopped = false;
        agent.speed = Random.Range(minSpeed.Value, maxSpeed.Value);

        if (aiTargetController.GetTargets(aiEntity.CurrentIndexTarget).RandomNode == null) return;
        
        currentTargetPosition = aiTargetController.GetTargets(aiEntity.CurrentIndexTarget).RandomNode.transform.position;

        agent.SetDestination(currentTargetPosition);
        //Debug.Log(gameObject.name+ " " + aiEntity.CurrentIndexTarget);
        timer = 0f;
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
            if (aiTargetController.GetTargetsCount() >= aiEntity.CurrentIndexTarget+1)
            {
                aiEntity.CurrentIndexTarget++;
                currentTargetPosition = aiTargetController.GetTargets(aiEntity.CurrentIndexTarget).RandomNode.transform.position;
            }
            return TaskStatus.Success;
        }

        
        timer += Time.deltaTime;
        if (timer > checkPathTimer)
        {
            if (agent.pathStatus != NavMeshPathStatus.PathComplete)
            {
                agent.ResetPath();
                //Debug.Log(gameObject.name  + " Path error");
                return TaskStatus.Failure;
            }
        }
        
        return TaskStatus.Running;
    }

 
}