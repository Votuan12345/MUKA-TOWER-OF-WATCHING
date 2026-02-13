using System;

public class BTCondition : BTNode
{
    private readonly Func<BotContext, bool> _condition;

    public BTCondition(Func<BotContext, bool> condition)
    {
        _condition = condition;
    }

    public override BTStatus Tick(BotContext context)
    {
        return _condition(context) ? BTStatus.Success : BTStatus.Failure;
    }
}