using UnityEngine;

public class BotChaseState : IState
{
    private readonly BotAI bot;
    private readonly StateMachine stateMachine;

    public BotChaseState(BotAI bot)
    {
        this.bot = bot;
    }

    public void Enter()
    {
    }

    public void Execute()
    {
        if (bot.CurrentTarget == null)
            return;

        float distance = Vector3.Distance(bot.transform.position, bot.CurrentTarget.GetTransform().position);

        if (distance <= bot.AttackRange)
        {
            bot?.StateMachine.ChangeState<BotAttackState>();
        }
        else
        {
            bot.MoveTowards(bot.CurrentTarget.GetTransform().position);
        }
    }

    public void Exit()
    {
    }
}