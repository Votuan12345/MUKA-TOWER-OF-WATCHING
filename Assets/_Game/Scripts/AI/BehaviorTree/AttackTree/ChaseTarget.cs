using NHT;
using UnityEngine;
using UnityEngine.AI;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskCategory("Custom/Combat")]
    [TaskDescription("Chases the target using NavMeshAgent")]
    public class ChaseTarget : Action
    {
        [SerializeField] private AIEntity aiEntity;
        [SerializeField] private AIItemManager itemManager;
        [SerializeField] private SharedFloat updateRate = 0.2f;
        [SerializeField] private SharedFloat rotationSpeed = 5f;
        [SerializeField] private NHTCharacterAnimationManager anim;
        public SharedFloat minSpeed = 3f;
        public SharedFloat maxSpeed = 7f;
        [SerializeField] private NavMeshAgent m_Agent;
        private float m_NextUpdateTime;
        private float timer = 0f;
        private const float totalTimer = 3f;
        

        public override void OnStart()
        {
            m_NextUpdateTime = 0f;
            timer = 0f;
            
            m_Agent.speed = Random.Range(minSpeed.Value, maxSpeed.Value);
        }

        public override TaskStatus OnUpdate()
        {
            anim.UpdateAnimation(m_Agent.velocity, true);
            if (aiEntity.target == null)
                return TaskStatus.Failure;
            
            // Fix Bug:
            if(!aiEntity.target.TryGetComponent(out ICharacterIdentity identity))
                return TaskStatus.Failure;
            
            if(identity.IsKnocked || identity.IsInvincible) return TaskStatus.Failure;
            //
            
            if (m_Agent == null || !m_Agent.isOnNavMesh)
                return TaskStatus.Failure;

            if (Time.time >= m_NextUpdateTime)
            {
                m_Agent.SetDestination(aiEntity.target.position);
                m_NextUpdateTime = Time.time + updateRate.Value;
            }
            
            // fix bug: 
            timer += Time.deltaTime;
            if (timer > totalTimer)
            {
                return TaskStatus.Failure;
                timer = 0f;
            }
            
            float distanceToTarget = Vector3.Distance(transform.position, aiEntity.target.position);
            
            //fix bug:
            if(distanceToTarget > 8f) // If target is too far, stop chasing and return failure to trigger other behaviors like patrolling
                return TaskStatus.Failure;
            
            if (distanceToTarget <= m_Agent.stoppingDistance+1)
            {
                // m_Agent.isStopped = true;
                anim.UpdateAnimation(Vector3.zero, false);
                itemManager.ActiveItem();
                return TaskStatus.Success;
            }

            return TaskStatus.Running;
        }

        public override void OnEnd()
        {
            if (m_Agent != null && m_Agent.isOnNavMesh)
            {
                // m_Agent.isStopped = true;
                // m_Agent.ResetPath();
            }
        }
    }
}