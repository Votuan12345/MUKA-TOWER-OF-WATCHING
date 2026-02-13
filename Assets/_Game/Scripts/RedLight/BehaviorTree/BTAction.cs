using System;

public class BTAction : BTNode
{
    private readonly Func<BotContext, BTStatus> _action;

    public BTAction(Func<BotContext, BTStatus> action)
    {
        _action = action;
    }

    public override BTStatus Tick(BotContext context)
    {
        return _action(context);
    }
}