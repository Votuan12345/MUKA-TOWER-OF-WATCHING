using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using DG.Tweening;

public class UIHoldingInteract : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Header("UI Components")]
    [SerializeField] private TMP_Text infoText;
    [SerializeField] private TMP_Text actionText;
    [SerializeField] private Image fillBar;
    [SerializeField] private Image background;
    
    [Header("Settings")]
    [SerializeField] private Vector3 screenOffset = new Vector3(0, 200f, 0);
    [SerializeField] private float defaultHoldTime = 0.5f;
    [SerializeField] private float scaleMin = 0.5f;
    [SerializeField] private float scaleMax = 1.5f;
    [SerializeField] private float scaleDistance = 10f;
    [SerializeField] private float backgroundFadeAlpha = 0f;
    [SerializeField] private float backgroundScaleMultiplier = 1.6f;
    [SerializeField] private float animationDuration = 0.3f;

    private Camera mainCamera;
    private Transform targetTransform;
    private RectTransform rectTransform;
    
    private bool isHolding = false;
    private bool isScaleAnimating = false;
    private float holdTimer = 0f;
    private float currentHoldTime;
    private Coroutine holdCoroutine;
    
    private Action onActionComplete;
    private string currentActionText;
    private string currentInfoText;

    #region Unity Lifecycle
    private void Awake()
    {
        rectTransform = transform as RectTransform;
        mainCamera = Camera.main;
    }

    private void Start()
    {
        InitializeUI();
    }

    private void Update()
    {
        if (targetTransform == null) return;

        UpdatePosition();
        
        if (!isScaleAnimating)
        {
            UpdateScale();
        }
    }

    private void OnDestroy()
    {
        StopHoldCoroutine();
        transform.DOKill();
        if (background != null) background.DOKill();
    }
    #endregion

    #region Initialization
    private void InitializeUI()
    {
        SetUIActive(false);
        
        if (fillBar != null)
            fillBar.fillAmount = 0f;
    }

    public void Setup(Transform target)
    {
        targetTransform = target;
    }
    #endregion

    #region Public Methods
    public void Show(string actionTextContent, string infoTextContent, Action onComplete, float holdTime = -1f)
    {
        currentActionText = actionTextContent;
        currentInfoText = infoTextContent;
        onActionComplete = onComplete;
        currentHoldTime = holdTime > 0 ? holdTime : defaultHoldTime;

        UpdateTexts();
        ShowUI();
    }
    
    public void Hide()
    {
        StopHoldCoroutine();
        SetUIActive(false);
        ResetData();
        ResetUIEffects();
    }

    public bool IsUIActive() => gameObject.activeInHierarchy;
    #endregion

    #region Hold Interaction System
    public void OnPointerDown(PointerEventData eventData)
    {
        if (onActionComplete == null) return;
        StartHolding();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        StopHolding();
    }

    private void StartHolding()
    {
        if (isHolding) return;

        isHolding = true;
        isScaleAnimating = true;
        holdTimer = 0f;
        fillBar.fillAmount = 0f;

        AnimateBackground();
        SetTextsActive(false);

        holdCoroutine = StartCoroutine(HoldCoroutine());
    }

    private void StopHolding()
    {
        if (!isHolding) return;

        isHolding = false;
        isScaleAnimating = false;
        StopHoldCoroutine();
        fillBar.fillAmount = 0f;
    }

    private void StopHoldCoroutine()
    {
        if (holdCoroutine != null)
        {
            StopCoroutine(holdCoroutine);
            holdCoroutine = null;
        }
        ResetUIEffects();
    }

    private IEnumerator HoldCoroutine()
    {
        while (isHolding && holdTimer < currentHoldTime)
        {
            holdTimer += Time.deltaTime;
            fillBar.fillAmount = holdTimer / currentHoldTime;
            yield return null;
        }

        if (isHolding && holdTimer >= currentHoldTime)
        {
            OnHoldComplete();
        }
    }

    private void OnHoldComplete()
    {
        StopHolding();
        ExecuteAction();
        Hide();
    }
    #endregion

    #region Action Execution
    private void ExecuteAction()
    {
        onActionComplete?.Invoke();
    }
    #endregion

    #region Private Methods
    private void ShowUI()
    {
        SetUIActive(true);
        ResetUIEffects();
    }

    private void SetUIActive(bool active)
    {
        gameObject.SetActive(active);
        if (active && fillBar != null)
            fillBar.fillAmount = 0f;
    }

    private void UpdateTexts()
    {
        if (actionText != null) actionText.text = currentActionText;
        if (infoText != null) infoText.text = currentInfoText;
    }

    private void SetTextsActive(bool active)
    {
        if (infoText != null) infoText.gameObject.SetActive(active);
        if (actionText != null) actionText.gameObject.SetActive(active);
    }

    private void AnimateBackground()
    {
        if (background == null) return;

        background.DOFade(backgroundFadeAlpha, animationDuration);
        background.rectTransform.DOScale(backgroundScaleMultiplier, animationDuration);
    }

    private void ResetUIEffects()
    {
        isScaleAnimating = false;
        
        if (background != null)
        {
            background.DOKill();
            background.color = new Color(background.color.r, background.color.g, background.color.b, 1f);
            background.rectTransform.localScale = Vector3.one;
        }

        SetTextsActive(true);
    }

    private void ResetData()
    {
        currentActionText = string.Empty;
        currentInfoText = string.Empty;
        onActionComplete = null;
        currentHoldTime = defaultHoldTime;
    }

    private void UpdatePosition()
    {
        Vector3 screenPos = mainCamera.WorldToScreenPoint(targetTransform.position);
        rectTransform.position = screenPos + screenOffset;
    }

    private void UpdateScale()
    {
        float distance = Vector3.Distance(mainCamera.transform.position, targetTransform.position);
        float scaleFactor = Mathf.Clamp(scaleDistance / distance, scaleMin, scaleMax);
        rectTransform.localScale = Vector3.one * scaleFactor;
    }
    #endregion
}