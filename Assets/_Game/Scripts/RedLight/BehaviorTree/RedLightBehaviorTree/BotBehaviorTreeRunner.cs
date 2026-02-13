using System;
using System.Collections.Generic;
using NHT;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

[RequireComponent(typeof(NavMeshAgent))]
public class BotBehaviorTreeRunner : MonoBehaviour
{
    [Header("Cấu hình Bot")]
    [SerializeField] List<BotProfile> profiles = new List<BotProfile>();

    [Header("Tham chiếu")]
    [SerializeField] RedLightGameManager redLightGameManager;

    [SerializeField] RedLightAudioManager redLightAudioManager;
    [SerializeField] GameObject deadParticles;
    [SerializeField] List<Transform> finishLines = new List<Transform>();
    [SerializeField] private TextMeshPro name;
    public AIEntity aiEntity;
    private BTNode _rootNode;
    private NHTCharacterAnimationManager _animator;
    private BotContext _context;
    private Vector3 defaultTransform;
    private void Awake()
    {
        // ─── Lấy index “round-robin” từ RedLightGameManager ───
        defaultTransform = transform.position;
        int profileCount = profiles.Count;
        int profileIndex = 0;
        if (redLightGameManager != null && profileCount > 0)
            profileIndex = redLightGameManager.GetNextProfileIndex(profileCount);

        // int finishCount = finishLines.Count;
        // int finishIndex = 0;
        // if (redLightGameManager != null && finishCount > 0)
        //     finishIndex = redLightGameManager.GetNextFinishLineIndex(finishCount);
        // ─── 2. Chọn finishLine gần nhất ───
        Transform nearestFinish = null;
        float minDist = float.MaxValue;
        Vector3 myPos = transform.position;
        foreach (var fl in finishLines)
        {
            float d = Vector3.SqrMagnitude(fl.position - myPos);
            if (d < minDist)
            {
                minDist = d;
                nearestFinish = fl;
            }
        }
        // Nếu danh sách empty thì fallback
        if (nearestFinish == null && finishLines.Count > 0)
            nearestFinish = finishLines[0];
        // Chọn profile và finishLine dựa vào index vừa lấy
        var profile = profiles[profileIndex];
        // var finishLineTransform = finishLines[finishIndex];
        // ─── Cấu hình NavMeshAgent, Animator, Random speed, Name ───
        var agent = GetComponent<NavMeshAgent>();
        _animator = GetComponentInChildren<NHTCharacterAnimationManager>();
        name = GetComponentInChildren<TextMeshPro>();
        float randomSpeed = Random.Range(profile.minSpeed, profile.maxSpeed);
        name.text = DataManager.Ins.LoadRandomPlayerName();

        agent.speed = randomSpeed;
        agent.avoidancePriority = Random.Range(30, 70);

        agent.stoppingDistance = 0.5f;
        _context = new BotContext
        {
            Agent = agent,
            Animator = _animator,
            Profile = profile,
            GameManager = redLightGameManager,
            AudioManager = redLightAudioManager,
            FinishLine = nearestFinish,
            ReactionTimer = 0f,
            IntendsToStop = false,
            IsDead = false,
            IsWandering = false,
            WanderTimer = 0f,
            WanderTarget = Vector3.zero,
            AIEntity =  aiEntity,
            // DeadParticle = deadParticles
        };
        BuildBehaviorTree();
    }
    

    private void BuildBehaviorTree()
    {
        var nodeCheckDead = new BTSequence(new CheckIsDead());

        // [1] CheckAtFinish → Stop + Finish
        var nodeFinishSequence = new BTSequence(
            new CheckAtFinish(),
            new ActionStopAgent(),
            new ActionFinish(),
            new ActionWanderInPlace()

        );
        var nodeGameNotActive = new BTSequence(
            new BTCondition(ctx => !ctx.GameManager.isGameActive || ctx.GameManager.isPreparationPhase),
            new ActionWanderInPlace()
        );
        // [2] GreenLight: Reaction → Run → Move
        var nodeGreenSequence = new BTSequence(
            new CheckIsGameActive(),
            new CheckGreenLight(),
            new StartReactionToGreen(),
            new ActionRandomizeSpeed(),
            new ActionMoveToFinish()
        );

        // [3.1] Stop khi red
        var nodeStopSequence = new BTSequence(
            new BTCondition(ctx => ctx.IntendsToStop),
            new ActionStopAgent()
        );
        // [3.2] Die khi liều chạy
        var nodeDieSequence = new BTSequence(
            new BTCondition(ctx => !ctx.IntendsToStop),
            new ActionDie()
        );
        var nodeStopOrDie = new BTSelector(nodeStopSequence, nodeDieSequence);

        var nodeRedSequence = new BTSequence(
            new CheckIsGameActive(),
            new CheckRedLight(),
            new StartReactionToRed(),
            nodeStopOrDie
        );

        _rootNode = new BTSelector(
            nodeCheckDead,
            nodeGameNotActive,
            nodeFinishSequence,
            nodeGreenSequence,
            nodeRedSequence
        );
    }

    public void SetBotFinishGame(bool value)
    {
        _context.IsAtFinishLine = value;
    }
    
    public void ResetBehaviorTree()
    {
        // Reset context
        _context.AIEntity.SetRecover();
        _context.Agent.Warp(defaultTransform);
        _context.Reset();
        
        // Rebuild tree
        BuildBehaviorTree();
        
        // Reset animation
        if (_animator != null)
        {
            _animator.UpdateAnimation(Vector3.zero, false);
        }
    }
    private void Update()
    {
        _rootNode.Tick(_context);
        _animator.UpdateAnimation(_context.Agent.velocity, true);

    }
}