using System;
using System.Collections;
using BehaviorDesigner.Runtime;
using Gilzoide.UpdateManager;
using NHT;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

public class AIEntity : MonoBehaviour, ICharacterIdentity, IUpdatable
{
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private NHTCharacterAnimationManager animationManager;
    [SerializeField] private AgentLinkMover agentLinkMover;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private Behaviour aIBehaviour;
    [SerializeField] private AITargetController aiTargetController;

    public NavMeshAgent Agent => agent;
    public bool CanAttack { get; set; } = true;

    public bool canAutoRecover = true;
    public bool IsKnockedBack => isKnockedBack;
    public bool IsRecoveringFromKnockBack => isRecoveringFromKnockback;
    public bool IsKnocked => isKnockedBack;
    public NHTCharacterAnimationManager AnimationManager => animationManager;

    public AITargetController AITargetController => aiTargetController;

    // Fix Bug
    public int CurrentIndexTarget { get; set; } = 0;
    [ReadOnly] public Transform target;

    private bool isKnockedBack;
    private bool isRecoveringFromKnockback;
    private Vector3 knockbackOrigin;
    private float knockbackForce;
    private OffMeshLinkMoveMethod currentLinkMethod;
    public bool IsRedLight { get; set; }

    private static readonly WaitForSeconds KnockbackDelay = new(3.5f);
    public bool IsInvincible { get; set; }
    private bool isOffMeshLink;
    private bool isPaused;

    // ─── Unity ───────────────────────────────────────────────────────────────

    private void OnValidate()
    {
        nameText ??= GetComponentInChildren<TMP_Text>();
        aIBehaviour ??= GetComponent<Behaviour>();
    }

    private void Awake() => animationManager?.Initialize();

    private void OnEnable()
    {
        UpdateManager.Instance.Register(this);
        nameText.text = DataManager.Ins.LoadRandomPlayerName();
        WorldCameraFollowManager.Ins.Register(nameText.transform);
        agentLinkMover.OnLinkStart += OnLinkStart;
        agentLinkMover.OnLinkEnd += OnLinkEnd;
    }

    private void Start()
    {
        agent.obstacleAvoidanceType = ObstacleAvoidanceType.NoObstacleAvoidance;
    }

    private void OnDisable()
    {
        UpdateManager.Instance.Unregister(this);
        WorldCameraFollowManager.Ins.Unregister(nameText.transform);
        agentLinkMover.OnLinkStart -= OnLinkStart;
        agentLinkMover.OnLinkEnd -= OnLinkEnd;
    }

    // ─── IUpdatable ──────────────────────────────────────────────────────────

    public void ManagedUpdate()
    {
        if (isKnockedBack) HandleKnockBack();
    }

    // ─── Link Events ─────────────────────────────────────────────────────────

    private void OnLinkStart(OffMeshLinkMoveMethod method)
    {
        if (isPaused && IsRedLight && !IsKnocked)
        {
            SetAgentActive(false);
            animationManager.PlayFalling(false);
        }

        currentLinkMethod = method;
        isOffMeshLink = true;
    }

    private void OnLinkEnd(OffMeshLinkMoveMethod method)
    {
        if (method != OffMeshLinkMoveMethod.Ladder && !IsGrounded())
        {
            Debug.Log("Falling from off-mesh link without landing! Applying damage.");
            TakeDamage(Vector3.down, 10f);
        }

        agent.CompleteOffMeshLink();

        isOffMeshLink = false;

        if (isPaused && IsRedLight && !IsKnocked)
        {
            SetAgentActive(false);
            animationManager.PlayFalling(false);
        }
    }

    // ─── Public API ──────────────────────────────────────────────────────────

    public void TakeDamage(Vector3 attackerPosition = default, float forceAmount = 0f)
    {
//        Debug.Log(gameObject.name);
        knockbackOrigin = attackerPosition;
        knockbackForce = forceAmount;
        isKnockedBack = true;

        target = null;
    }

    public void SetPauseCharacter(bool pause)
    {
        if (isRecoveringFromKnockback) return;

        // if (pause && currentLinkMethod != OffMeshLinkMoveMethod.Ladder && !IsGrounded())
        // {
        //     //Debug.Log("AI SetPauseCharacter called without landing! Applying damage.");
        //     TakeDamage(Vector3.down, 10f);
        //     return;
        // }
        isPaused = pause;

        if (pause)
        {
            if (!agent.isOnOffMeshLink || (agent.isOnOffMeshLink && currentLinkMethod == OffMeshLinkMoveMethod.Ladder))
            {
                SetAgentActive(false);
                animationManager.PlayFalling(false);
            }

            //StartCoroutine(CheckFalling());
        }
        else
        {
            SetAgentActive(true);
            animationManager.PlayFalling(false);
        }
    }

    private IEnumerator CheckFalling()
    {
        if (agent.isOnOffMeshLink && currentLinkMethod == OffMeshLinkMoveMethod.Ladder) yield break;

        while (isPaused && !IsKnocked && !agent.enabled)
        {
            if (!IsGrounded())
            {
                TakeDamage(Vector3.down, 10f);
                yield break;
            }

            yield return null;
        }
    }

    public void SetRecover()
    {
        //Debug.Log("SetRecover");
        animationManager.ResetAllVelocities();
        animationManager.SetAllRigidbodiesKinematic(true);
        animationManager.PlayFalling(false);
        SetAgentActive(true);
        isRecoveringFromKnockback = false;
    }

    public Transform GetTransform() => transform;

    public void SetCharacterPosition(Vector3 position, bool instant)
    {
        if (isKnockedBack || isRecoveringFromKnockback) return;
        if (instant) agent.Warp(position);
        else agent.SetDestination(position);
    }

    // ─── Private ─────────────────────────────────────────────────────────────

    private void HandleKnockBack()
    {
        isKnockedBack = false;
        isRecoveringFromKnockback = true;

        //Debug.Log("AI Knocked Back!");
        SetAgentActive(false);
        animationManager.SetAllRigidbodiesKinematic(false);
        animationManager.PlayFalling(true);

        if (knockbackOrigin != default)
            animationManager.ApplyKnockbackForce(knockbackOrigin, knockbackForce);

        if (canAutoRecover)
            StartCoroutine(RecoverCoroutine());
    }

    // private IEnumerator RecoverCoroutine()
    // {
    //     yield return KnockbackDelay;
    //     yield return new WaitUntil(() => animationManager.IsRagdollStopped());
    //     Debug.Log("AI Recovered!");
    //     SetRecover();
    // }

    // fix bug: error occurs when ragdoll is still moving after knockback delay, causing AI to recover while still in motion
    private IEnumerator RecoverCoroutine()
    {
        yield return KnockbackDelay;

        float maxWaitTime = 3f;
        float timer = 0f;

        while (!animationManager.IsRagdollStopped() && timer < maxWaitTime)
        {
            timer += Time.deltaTime;
            yield return null;
        }

        yield return new WaitForSeconds(Random.Range(0.5f, 3f));

        SetRecover();
        if (aiTargetController == null) yield break;
        aiTargetController.SetBotInRandomTarget(gameObject);
    }

    private void SetAgentActive(bool active)
    {
        agent.enabled = active;
        agentLinkMover.enabled = active;
    }

    //private bool IsGrounded() => Physics.Raycast(transform.position, Vector3.down, 1f);

    //Fix Bug
    private bool IsGrounded()
    {
        return Physics.SphereCast(
            transform.position + Vector3.up * 0.4f,
            0.2f,
            Vector3.down,
            out RaycastHit hit,
            0.6f,
            layerMask: 1 << 0,
            QueryTriggerInteraction.Ignore
        );
    }

    Coroutine jumpingCoroutine;
    
    [Button("Test Jump")]
    public void Jump()
    {
        if(isKnockedBack || isRecoveringFromKnockback) return;
        if (!agent.isOnNavMesh && agent.enabled) return;
        if (agent.isOnOffMeshLink && agent.enabled) return;
        
        if(jumpingCoroutine != null) StopCoroutine(jumpingCoroutine);

        jumpingCoroutine = StartCoroutine(JumpCoroutine());
    }

    private IEnumerator JumpCoroutine()
    {
        if (agent.isOnNavMesh) agent.isStopped = true;
        yield return StartCoroutine(agentLinkMover.JumpCoroutine(0.7f, 0.35f));
        if (agent.isOnNavMesh) agent.isStopped = false;
        jumpingCoroutine = null;
    }
    
    public void ShowBloodFX()
    {
        animationManager.ShowBloodFX();
        animationManager.ShowBloodAreaFX();
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position + Vector3.up * 0.4f, 0.2f);
        Gizmos.color = Color.blue;
        Vector3 pos = transform.position + Vector3.up * 0.4f + Vector3.down * 0.2f;
        Gizmos.DrawLine(pos, pos + Vector3.down * 0.6f);
    }
#endif
}