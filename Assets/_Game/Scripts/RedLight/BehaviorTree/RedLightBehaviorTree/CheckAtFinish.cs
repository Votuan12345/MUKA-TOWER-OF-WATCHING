using UnityEngine;
using UnityEngine.AI;

public class CheckAtFinish : BTNode
{
    public override BTStatus Tick(BotContext context)
    {
        if (context.IsAtFinishLine)
            return BTStatus.Success;
        float dist = Vector3.Distance(context.Agent.transform.position, context.FinishLine.position);
        return (dist <= context.Agent.stoppingDistance) ? BTStatus.Success : BTStatus.Failure;
    }
}
public class ActionFinish : BTNode
{
    public override BTStatus Tick(BotContext context)
    {
        // Bot đã hoàn thành, dừng agent, có thể play animation...
        context.Agent.isStopped = true;
        // (Bạn có thể thêm logic celebratory animation ở đây)
        return BTStatus.Success;
    }
}
public class CheckIsGameActive : BTNode
{
    public override BTStatus Tick(BotContext context)
    {
        return (context.GameManager.isGameActive && !context.GameManager.isGameOver)
            ? BTStatus.Success : BTStatus.Failure;
    }
}
public class CheckGreenLight : BTNode
{
    public override BTStatus Tick(BotContext context)
    {
        return context.GameManager.isGreenLight ? BTStatus.Success : BTStatus.Failure;
    }
}
/// <summary>
/// Khi phát hiện đèn xanh và bot chưa di chuyển (Agent.isStopped == true),
/// bắt đầu đếm reactionDelay. 
/// Nếu reactionDelay chưa hết → return Running.
/// Nếu reactionDelay hết → return Success (để sang node thực hành động Move).
/// </summary>
public class StartReactionToGreen : BTNode
{
    public override BTStatus Tick(BotContext context)
    {
        if (!context.IsReacting)
        {
            context.ReactionTimer = context.Profile.reactionDelay;
            context.IsReacting = true;
            return BTStatus.Running;
        }
        // Đang đếm
        context.ReactionTimer -= Time.deltaTime;
        if (context.ReactionTimer > 0f)
            return BTStatus.Running;

        // ReactionDelay đã xong
        context.IsReacting = false;
        return BTStatus.Success;
    }
}
public class ActionMoveToFinish : BTNode
{
    public override BTStatus Tick(BotContext context)
    {
        // if (context.Animator != null)
        // {
        //     context.Animator.UpdateAnimation(context.Agent.velocity, true);
        // }
        context.HasFinishedRedReaction = false;

        if (!context.Agent.hasPath 
            || context.Agent.destination != context.FinishLine.position)
        {
            context.Agent.SetDestination(context.FinishLine.position);
        }
        context.Agent.isStopped = false;
        return BTStatus.Success;
    }
}

public class CheckRedLight : BTNode
{
    public override BTStatus Tick(BotContext context)
    {
        return context.GameManager.isRedLight ? BTStatus.Success : BTStatus.Failure;
    }
}
/// <summary>
/// Tương tự StartReactionToGreen nhưng sau khi reactionDelay xong, sẽ random để gán IntendsToStop.
/// </summary>
public class StartReactionToRed : BTNode
{
    public override BTStatus Tick(BotContext context)
    {
        if (context.HasFinishedRedReaction)
            return BTStatus.Success;
        if (!context.IsReacting)
        {
            context.ReactionTimer = context.Profile.reactionDelay;
            context.IsReacting = true;
            return BTStatus.Running;
        }

        context.ReactionTimer -= Time.deltaTime;
        if (context.ReactionTimer > 0f)
            return BTStatus.Running;
        context.HasFinishedRedReaction = true;

        // ReactionDelay đã xong → quyết định dừng hay liều
        context.IsReacting = false;
        float r = Random.value;
        context.IntendsToStop = (r <= context.Profile.stopProbabilityOnRed);
        return BTStatus.Success;
    }
}
public class ActionStopAgent : BTNode
{
    public override BTStatus Tick(BotContext context)
    {
        context.Agent.isStopped = true;
        // if (context.Animator != null)
        // {
        //     context.Animator.UpdateAnimation(Vector3.zero, false);
        // }
        return BTStatus.Success;
    }
}

public class ActionDie : BTNode
{
    public override BTStatus Tick(BotContext context)
    {
        // Kết quả là bot liều chạy (IntendsToStop == false). 
        // Gọi GameManager hoặc trigger hiệu ứng “bị bắn”, xóa object.
        context.Agent.isStopped = true;
        if (context.Animator != null)
        {
            context.Animator.UpdateAnimation(Vector3.zero, false);
            context.AIEntity.TakeDamage(context.AIEntity.transform.forward, 10);
            context.AIEntity.ShowBloodFX();
            // context.Animator.SetBoolAnimation(CharacterAnimationController.Dead, true);
        }
        if(context.AudioManager!=null)
            context.AudioManager.PlayShootingSound();
        // context.DeadParticle.SetActive(true);
        context.IsDead = true;

        return BTStatus.Success;
    }
}
public class CheckIsDead : BTNode
{
    public override BTStatus Tick(BotContext context)
    {
        return context.IsDead 
            ? BTStatus.Success    // Nếu đã chết → BT dừng (thành công chuyển sang nhánh xử lý “đã Dead”)
            : BTStatus.Failure;   // Nếu chưa chết → chuyển tiếp sang nhánh kế
    }
}
public class ActionWanderInPlace : BTNode
{
    public override BTStatus Tick(BotContext context)
    {
        if (!context.IsWandering)
        {
            context.WanderTimer = context.Profile.wanderDelay;
            Vector3 randomOffset = Random.insideUnitSphere * context.Profile.wanderRadius;
            randomOffset.y = 0f;
            Vector3 desired = context.Agent.transform.position + randomOffset;

            NavMeshHit hit;
            if (NavMesh.SamplePosition(desired, out hit, context.Profile.wanderRadius, NavMesh.AllAreas))
            {
                desired = hit.position;
            }

            context.WanderTarget = desired;
            context.Agent.SetDestination(desired);
            context.Agent.isStopped = false;

            // Bật Run animation để bot vừa đi vừa chơi run
            // if (context.Animator != null)
                // context.Animator.UpdateAnimation(context.Agent.velocity, true);

            context.IsWandering = true;
            return BTStatus.Running;
        }

        // Nếu đã đang wander, chờ đến khi tới gần WanderTarget
        if (!context.Agent.pathPending 
            && context.Agent.remainingDistance <= context.Agent.stoppingDistance)
        {
            // Vào trạng thái chờ wanderDelay trước khi quay lại tìm điểm khác
            context.Agent.isStopped = true;
            // if (context.Animator != null)
                // context.Animator.UpdateAnimation(Vector3.zero, false);

            context.WanderTimer -= Time.deltaTime;
            if (context.WanderTimer <= 0f)
            {
                // Kết thúc vòng wander
                context.IsWandering = false;
                return BTStatus.Success;
            }
            else
            {
                return BTStatus.Running;
            }
        }
        return BTStatus.Running;
    }
}
public class ActionRandomizeSpeed : BTNode
{
    public override BTStatus Tick(BotContext context)
    {
        float newSpeed = Random.Range(context.Profile.minSpeed, context.Profile.maxSpeed);
        context.Agent.speed = newSpeed;

        return BTStatus.Success;
    }
}
public enum BTStatus { Success, Failure, Running }

public abstract class BTNode
{
    public abstract BTStatus Tick(BotContext context);
}