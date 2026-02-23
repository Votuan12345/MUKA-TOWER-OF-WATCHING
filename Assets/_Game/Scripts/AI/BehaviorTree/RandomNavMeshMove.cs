using UnityEngine;
using UnityEngine.AI;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using NHT;


[TaskDescription("Selects a random reachable position on the NavMesh within the given radius and moves the agent toward it.")]
public class RandomNavMeshMove : Action
{
    public SharedFloat radius = 10f;
    public SharedFloat stopDistance = 0.5f;
    public SharedFloat minSpeed = 3f;
    public SharedFloat maxSpeed = 7f;
    private NavMeshAgent agent;
    private NHTCharacterAnimationManager anim;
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
        Vector3 randomDir = Random.insideUnitSphere * radius.Value;
        randomDir += transform.position;

        if (NavMesh.SamplePosition(randomDir, out NavMeshHit hit, radius.Value, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }

    public override TaskStatus OnUpdate()
    {
        if(agent.velocity.magnitude > 0.1f)
            anim.UpdateAnimation(agent.velocity, true);
        if (agent == null || !agent.enabled || !agent.isOnNavMesh)
        {
            anim.UpdateAnimation(Vector3.zero, false);
            return TaskStatus.Failure;
        }

        if (!agent.pathPending && agent.remainingDistance <= stopDistance.Value)
        {
            anim.UpdateAnimation(Vector3.zero, true);
            return TaskStatus.Success;
        }
        return TaskStatus.Running;
    }

    public override void OnReset()
    {
        radius = 10f;
        stopDistance = 0.5f;
        anim.UpdateAnimation(Vector3.zero, true);
    }
}