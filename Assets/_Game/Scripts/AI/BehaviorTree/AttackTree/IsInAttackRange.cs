using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskCategory("Custom/Combat")]
    [TaskDescription("Checks if target is within attack range")]
    public class IsInAttackRange : Conditional
    {
        [SharedRequired]
        [SerializeField] private AIEntity aiEntity;
        
        [SerializeField] private SharedFloat attackRange = 2.5f;

        public override TaskStatus OnUpdate()
        {
            if (aiEntity.target == null)
                return TaskStatus.Failure;

            float distance = Vector3.Distance(transform.position, aiEntity.target.position);
            
            return distance <= attackRange.Value ? TaskStatus.Success : TaskStatus.Failure;
        }
        
    }
}