using System.Collections.Generic;
using NHT;
using UnityEngine;
using UnityEngine.AI;


public class BotInstance : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float followDistance = 3f;
    [SerializeField] private float stopDistance = 2f;
    [SerializeField] private float pathUpdateRate = 0.2f;
    // Core components
    private readonly StateMachine _stateMachine = new StateMachine();
    [SerializeField] private Animator animator;
    [SerializeField] private NavMeshAgent navMeshAgent;
    [SerializeField] private NHTCharacterController characterController;
    [SerializeField] private Transform playerTransform;
    // Private fields for path timing
    private float _lastPathUpdateTime;
    //PublicField
    public NavMeshAgent NavMeshAgent => navMeshAgent;
    public Animator Animator => animator;
    public NHTCharacterController CharacterController => characterController;
    public Transform PlayerTransform => playerTransform;
    public float FollowDistance => followDistance;
    public float StopDistance => stopDistance;
    public float PathUpdateRate => pathUpdateRate;
    private void Awake()
    {
        // Disable NavMeshAgent movement since we're using NHTCharacterController
        if (navMeshAgent != null)
        {
            navMeshAgent.updatePosition = false;
            navMeshAgent.updateRotation = false;
        }
    }

    private void Start()
    {
        RegisterStates();
        _stateMachine.ChangeState<FollowPlayerState>();
    }

    private void Update()
    {
        _stateMachine.Update();
        if (navMeshAgent != null && characterController != null)
        {
            navMeshAgent.nextPosition = transform.position;
        }
    }
    

    private void RegisterStates()
    {
        _stateMachine.RegisterState(new IdleState(this));
        _stateMachine.RegisterState(new FollowPlayerState(this));

    }

    public void ChangeState<T>() where T : IState
    {
        _stateMachine.ChangeState<T>();
    }
    public bool ShouldUpdatePath()
    {
        if (Time.time - _lastPathUpdateTime >= pathUpdateRate)
        {
            _lastPathUpdateTime = Time.time;
            return true;
        }
        return false;
    }
    
}

