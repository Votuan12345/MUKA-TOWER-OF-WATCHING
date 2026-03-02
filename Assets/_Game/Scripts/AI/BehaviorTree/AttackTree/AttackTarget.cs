using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskCategory("Custom/Combat")]
    [TaskDescription("Faces and attacks the target")]
    public class AttackTarget : Action
    {
        [SharedRequired] [SerializeField] private AIEntity aiEntity;

        [SerializeField] private SharedFloat rotationSpeed = 10f;
        [SerializeField] private SharedInt itemSlotID = 0;
        [SerializeField] private AIItemManager itemManager;

        private float timer;
        private const float totalTimer = 3.0f;
        
        public override void OnAwake()
        {
        }

        public override void OnStart()
        {
            timer = 0f;
        }

        public override TaskStatus OnUpdate()
        {
            if (aiEntity.target == null)
                return TaskStatus.Failure;
            if(aiEntity.IsRedLight)
                return TaskStatus.Failure;
            
            FaceTarget();

            if (IsLookingAtTarget())
            {
                UseItem();
                return TaskStatus.Success;
            }
            
            // fix bug
            timer += Time.deltaTime;
            if (timer > totalTimer)
            {
                timer = 0f;
                return TaskStatus.Failure;
            }
            
            // Fix Bug: Invincible
            if (!aiEntity.TryGetComponent<ICharacterIdentity>(out var identity)) return TaskStatus.Failure;
            if(identity.IsInvincible) return TaskStatus.Failure;

            // Fix Bug: If target moves out of range while attacking, stop attacking and return failure
            if ((aiEntity.target.position - transform.position).sqrMagnitude > (2.5f * 2.5f))
            {
                return TaskStatus.Failure;
            }

            return TaskStatus.Running;
        }

        private void FaceTarget()
        {
            Vector3 direction = aiEntity.target.position - transform.position;
            direction.y = 0;

            if (direction.sqrMagnitude > 0.01f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    targetRotation,
                    Time.deltaTime * rotationSpeed.Value
                );
            }
        }

        private bool IsLookingAtTarget()
        {
            Vector3 directionToTarget = (aiEntity.target.position - transform.position).normalized;
            float angle = Vector3.Angle(transform.forward, directionToTarget);
            return angle < 15f;
        }

        private void UseItem()
        {
            itemManager.ActiveItem();
        }

        public override void OnEnd()
        {
        }
    }
}