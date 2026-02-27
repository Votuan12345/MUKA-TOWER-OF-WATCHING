using UnityEngine;

public class BotAttackState : IState
{
    private readonly BotAI bot;

    public BotAttackState(BotAI bot)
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

        if (distance > bot.AttackRange)
        {
            bot.StateMachine.ChangeState<BotChaseState>();
            return;
        }

        bot.LookAt(bot.CurrentTarget.GetTransform().position);
        Attack();
    }

    public void Exit()
    {
    }

    private void Attack()
    {
        if(bot.CurrentTarget==null) return;
        if (!bot.CurrentTarget.IsKnocked && !bot.CurrentTarget.IsInvincible)
        {
            //Debug.Log($"Attacking {bot.CurrentTarget.GetTransform().name}");
            bot.CurrentTarget.TakeDamage(bot.transform.position, 100f);
            if (bot.Anim != null)
                bot.Anim.SetTrigger("Attack");
            bot.DetectionArea.RemoveTarget(bot.CurrentTarget);

        }
        //Debug.Log($"Attacking {bot.CurrentTarget.GetTransform().name}");
    }
}