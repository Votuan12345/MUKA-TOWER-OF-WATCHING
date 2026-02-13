using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

[TaskCategory("Parkour")]
[TaskDescription("Check if it's currently GREEN LIGHT")]
public class IsGreenLight : Conditional
{
    public override TaskStatus OnUpdate()
    {
        if (ParkourGameManager.Ins == null)
            return TaskStatus.Failure;

        bool isGreen = !ParkourGameManager.Ins.IsRedLight();
        
        return isGreen ? TaskStatus.Success : TaskStatus.Failure;
    }
}