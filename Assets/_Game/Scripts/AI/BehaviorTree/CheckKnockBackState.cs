using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
    public class CheckKnockBackState : Conditional
    {
        public AIEntity AIEntity;
        

        public override TaskStatus OnUpdate()
        {
            if (AIEntity.IsKnockedBack) {
                return TaskStatus.Success;
            }
            return TaskStatus.Failure;
        }
        
    }
}