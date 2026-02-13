using UnityEngine;

public class BotIdleState : IState
{
    private readonly BotAI bot;
    private readonly Vector3 initialPosition;
    private const float ARRIVAL_THRESHOLD = 0.1f;

    public BotIdleState(BotAI bot)
    {
        this.bot = bot;
        initialPosition = bot.transform.position;
    }

    public void Enter()
    {
        if (bot.Anim != null)
            bot.Anim.SetFloat("Speed", 0f);
    }

    public void Execute()
    {
        float distance = Vector3.Distance(bot.transform.position, initialPosition);

        if (distance > ARRIVAL_THRESHOLD)
        {
            bot.MoveTowards(initialPosition);
        }
        else
        {
            if (bot.Anim != null)
                bot.Anim.SetFloat("Speed", 0f);
        }
    }

    public void Exit()
    {
    }
}