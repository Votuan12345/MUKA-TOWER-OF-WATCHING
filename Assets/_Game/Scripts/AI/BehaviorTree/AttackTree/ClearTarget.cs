using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskCategory("Custom/Combat")]
    [TaskDescription("Clears the current target")]
    public class ClearTarget : Action
    {
        [SharedRequired]
        [SerializeField] private AIEntity aiEntity;

        public override TaskStatus OnUpdate()
        {
            aiEntity.target = null;
            return TaskStatus.Success;
        }
    }
}