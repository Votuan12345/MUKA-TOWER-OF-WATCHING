using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
    public class CheckGreenLightState : Conditional
    {
        public AIEntity AIEntity;
        
        public override TaskStatus OnUpdate()
        {
            if (AIEntity.IsRedLight) {
                return TaskStatus.Failure;
            }
            return TaskStatus.Success;
        }
        
    }
}