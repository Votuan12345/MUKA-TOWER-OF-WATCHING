using System;
using UnityEngine;
using DG.Tweening;

public interface ISwitchAction
{
    void Execute();
    void OnSwitchActivated(Switch sender);
}

// Base class cho Switch
public class Switch : MonoBehaviour
{
    [Header("Visual Settings")]
    [SerializeField] private Renderer switchRenderer;
    [SerializeField] private Color normalColor = Color.green;
    [SerializeField] private Color activeColor = Color.red;
    [SerializeField] private float colorTransitionSpeed = 0.3f;
    
    [Header("Collision Settings")]
    [SerializeField] private BoxCollider triggerCollider;
    
    [Header("Action Settings")]
    [SerializeField] private SwitchActionType actionType;
    private ISwitchAction currentAction;
    private bool isActivated = false;
    private Material switchMaterial;
    
    public enum SwitchActionType
    {
        StopVanishing,
        InstantVanish,
        DelayedVanish,
        TogglePlatform,
        Custom,
        ToggleVanish
    }

    private void OnValidate()
    {
        if (switchRenderer == null)
            switchRenderer = GetComponent<Renderer>();
            
        if (triggerCollider == null)
        {
            triggerCollider = gameObject.AddComponent<BoxCollider>();
            triggerCollider.isTrigger = true;
        }
    }

    private void Start()
    {
        // Tạo material instance
        if (switchRenderer != null)
        {
            switchMaterial = switchRenderer.materials[1];
            switchMaterial.color = normalColor;
        }
        
        // Setup action dựa trên type
        SetupAction();
    }

    private void SetupAction()
    {
        switch (actionType)
        {
            case SwitchActionType.StopVanishing:
                currentAction = GetComponent<StopVanishingAction>();
                break;
            case SwitchActionType.InstantVanish:
                currentAction = GetComponent<InstantVanishAction>();
                break;
            case SwitchActionType.ToggleVanish:
                currentAction = GetComponent<ToggleVanishAction>();
                break;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isActivated)
        {
            ActivateSwitch();
        }
    }

    public void ActivateSwitch()
    {
        if (isActivated) return;
        
        isActivated = true;
        
        AudioManager.Ins.PlaySFX("ButtonActive");
        
        // Đổi màu sang đỏ
        if (switchMaterial != null)
        {
            switchMaterial.DOColor(activeColor, colorTransitionSpeed);
        }
        
        // Thực thi action
        currentAction?.OnSwitchActivated(this);
        currentAction?.Execute();
        DOVirtual.DelayedCall(3, () => DeactivateSwitch());
    }

    public void DeactivateSwitch()
    {
        isActivated = false;
        
        // Đổi màu về bình thường
        if (switchMaterial != null)
        {
            switchMaterial.DOColor(normalColor, colorTransitionSpeed);
        }
    }

    public bool IsActivated => isActivated;
}