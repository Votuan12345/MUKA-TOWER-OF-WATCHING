using System.Collections;
using BehaviorDesigner.Runtime;
using Gilzoide.UpdateManager;
using NHT;
using TMPro;
using UnityEngine;
using UnityEngine.AI;

public class AIEntity : MonoBehaviour, ICharacterIdentity, IUpdatable
{
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private NHTCharacterAnimationManager animationManager;
    [SerializeField] private AgentLinkMover agentLinkMover;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private Behaviour aIBehaviour;

    public NavMeshAgent Agent => agent;
    public bool CanAttack { get; set; } = true;
    public bool canAutoRecover = true;
    public bool IsKnockedBack => isKnockedBack;
    public bool IsRecoveringFromKnockBack => isRecoveringFromKnockback;
    public bool IsKnocked => isKnockedBack;

    [HideInInspector] public Transform target;

    private bool isKnockedBack;
    private bool isRecoveringFromKnockback;
    private Vector3 knockbackOrigin;
    private float knockbackForce;
    private OffMeshLinkMoveMethod currentLinkMethod;

    private static readonly WaitForSeconds KnockbackDelay = new(3.5f);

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

    private void OnLinkStart(OffMeshLinkMoveMethod method) => currentLinkMethod = method;

    private void OnLinkEnd(OffMeshLinkMoveMethod method)
    {
        if (method != OffMeshLinkMoveMethod.Ladder && !IsGrounded())
            TakeDamage(Vector3.down, 10f);
    }

    // ─── Public API ──────────────────────────────────────────────────────────

    public void TakeDamage(Vector3 attackerPosition = default, float forceAmount = 0f)
    {
        knockbackOrigin = attackerPosition;
        knockbackForce = forceAmount;
        isKnockedBack = true;
    }

    public void SetPauseCharacter(bool pause)
    {
        if (isRecoveringFromKnockback) return;

        if (pause && currentLinkMethod != OffMeshLinkMoveMethod.Ladder && !IsGrounded())
        {
            TakeDamage(Vector3.down, 10f);
            return;
        }

        SetAgentActive(!pause);
        animationManager.PlayFalling(pause);
    }

    public void SetRecover()
    {
        animationManager.ResetAllVelocities();
        animationManager.SetAllRigidbodiesKinematic(true);
        animationManager.PlayFalling(false);
        SetAgentActive(true);
        isRecoveringFromKnockback = false;
    }

    public Transform GetTransform() => transform;

    public void SetCharacterPosition(Vector3 position, bool instant)
    {
        if(isKnockedBack || isRecoveringFromKnockback) return;
        if (instant) agent.Warp(position);
        else agent.SetDestination(position);
    }

    // ─── Private ─────────────────────────────────────────────────────────────

    private void HandleKnockBack()
    {
        isKnockedBack = false;
        isRecoveringFromKnockback = true;

        SetAgentActive(false);
        animationManager.SetAllRigidbodiesKinematic(false);
        animationManager.PlayFalling(true);

        if (knockbackOrigin != default)
            animationManager.ApplyKnockbackForce(knockbackOrigin, knockbackForce);

        if (canAutoRecover)
            StartCoroutine(RecoverCoroutine());
    }

    private IEnumerator RecoverCoroutine()
    {
        yield return KnockbackDelay;
        yield return new WaitUntil(() => animationManager.IsRagdollStopped());
        SetRecover();
    }

    private void SetAgentActive(bool active)
    {
        agent.enabled = active;
        agentLinkMover.enabled = active;
    }

    private bool IsGrounded() => Physics.Raycast(transform.position, Vector3.down, 1f);
}