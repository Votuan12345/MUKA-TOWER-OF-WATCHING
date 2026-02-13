using UnityEngine;
using DG.Tweening;

public class ItemFloatEffect : MonoBehaviour
{
    [Header("Float Settings")]
    [SerializeField] private float floatHeight = 0.5f;
    [SerializeField] private float floatDuration = 2f;
    
    [Header("Rotation Settings")]
    [SerializeField] private float rotationSpeed = 90f;
    
    [Header("Scale Pulse (Optional)")]
    [SerializeField] private bool enableScalePulse = true;
    [SerializeField] private float pulseScale = 1.1f;
    [SerializeField] private float pulseDuration = 1f;
    
    private Vector3 startPosition;
    private DG.Tweening.Sequence floatSequence;
    
    private void Start()
    {
        startPosition = transform.position;
        SetupAnimation();
    }
    
    private void SetupAnimation()
    {
        // Kill existing tweens
        floatSequence?.Kill();
        
        // Float animation
        floatSequence = DOTween.Sequence()
            .Append(transform.DOMoveY(startPosition.y + floatHeight, floatDuration).SetEase(Ease.InOutSine))
            .Append(transform.DOMoveY(startPosition.y, floatDuration).SetEase(Ease.InOutSine))
            .SetLoops(-1);
        
        // Rotation animation
        transform.DORotate(new Vector3(0, 360, 0), 360f / rotationSpeed, RotateMode.FastBeyond360)
            .SetLoops(-1, LoopType.Incremental)
            .SetEase(Ease.Linear);
        
        // Optional scale pulse
        if (enableScalePulse)
        {
            transform.DOScale(pulseScale, pulseDuration)
                .SetLoops(-1, LoopType.Yoyo)
                .SetEase(Ease.InOutSine);
        }
    }
    
    private void OnDisable()
    {
        // Cleanup tweens
        floatSequence?.Kill();
        transform.DOKill();
    }
    
    // Call this when item is collected
    public void OnItemCollected()
    {
        transform.DOScale(0f, 0.3f).SetEase(Ease.InBack);
        floatSequence?.Kill();
    }
}