using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using DG.Tweening;

public class ItemSlot : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
{
    [Header("UI")]
    [SerializeField] private Image icon;
    [SerializeField] private Image frame;
    [SerializeField] private GameObject lightEffect;
    [SerializeField] private Button button;
    [SerializeField] private CanvasGroup canvasGroup;
    
    private ItemData currentItem;
    private Action<ItemSlot> onSlotClicked;
    private Action<ItemSlot, ItemSlot> onSlotSwapped;
    
    private RectTransform rectTransform;
    private Canvas canvas;
    private Vector2 originalPosition;
    private Transform originalParent;
    private Tween scaleTween;
    
    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        button.onClick.AddListener(OnClicked);
    }
    
    #region Setup
    
    public void Setup(ItemData item, Action<ItemSlot> onClick, Action<ItemSlot, ItemSlot> onSwap)
    {
        currentItem = item;
        onSlotClicked = onClick;
        onSlotSwapped = onSwap;
        
        Refresh();
    }
    
    public void Refresh()
    {
        bool hasItem = currentItem != null;
        
        icon.gameObject.SetActive(hasItem);
        if (hasItem)
        {
            icon.sprite = currentItem.icon;
        }
        
        UpdateActiveState(ItemManager.Ins?.IsItemActive(currentItem) ?? false);
    }
    
    public void UpdateActiveState(bool isActive)
    {
        lightEffect.SetActive(isActive);
        
        if (isActive)
        {
            frame.transform.DOScale(1.1f, 0.3f).SetEase(Ease.OutBack);
        }
        else
        {
            frame.transform.DOScale(1f, 0.2f);
        }
    }
    
    #endregion
    
    #region Interaction
    
    private void OnClicked()
    {
        if (currentItem != null)
        {
            onSlotClicked?.Invoke(this);
            
            // Feedback
            scaleTween?.Kill(complete: true);
            scaleTween = transform.DOPunchScale(Vector3.one * 0.1f, 0.2f);
            
//            Debug.Log(transform.localScale);
            // Hide Tut
            if (currentItem.type == ItemType.LuckyBlock)
            {
                if (UIManager.Ins.GetUI<UIGamePlay>().HandAnimRandom.activeSelf)
                {
                    UIManager.Ins.GetUI<UIGamePlay>().HandAnimRandom.SetActive(false);
                }

                if (!DataManager.Ins.GetTutLuckyBox())
                {
                    DataManager.Ins.SetTutLuckyBox();
                }
            }
        }
    }
    
    #endregion
    
    #region Drag & Drop
    
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (currentItem == null) return;
        
        originalPosition = rectTransform.anchoredPosition;
        originalParent = transform.parent;
        
        canvasGroup.alpha = 0.6f;
        canvasGroup.blocksRaycasts = false;
        
        transform.SetParent(canvas.transform);
        transform.SetAsLastSibling();
        AudioManager.Ins.PlaySFX("ButtonPress");
    }
    
    public void OnDrag(PointerEventData eventData)
    {
        if (currentItem == null) return;
        
        rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
    }
    
    public void OnEndDrag(PointerEventData eventData)
    {
        if (currentItem == null) return;
        
        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;
        
        transform.SetParent(originalParent);
        rectTransform.anchoredPosition = originalPosition;
        AudioManager.Ins.PlaySFX("ButtonPlace");
    }
    
    public void OnDrop(PointerEventData eventData)
    {
        var draggedSlot = eventData.pointerDrag?.GetComponent<ItemSlot>();
        
        if (draggedSlot != null && draggedSlot != this)
        {
            onSlotSwapped?.Invoke(this, draggedSlot);
            Debug.Log("Now Swap");
            // Swap animation
            transform.DOPunchScale(Vector3.one * 0.15f, 0.3f);
        }
        
    }
    
    #endregion
    
    #region Getters
    
    public ItemData GetItem() => currentItem;
    
    public bool IsEmpty() => currentItem == null;
    
    #endregion

    private void OnDisable()
    {
        scaleTween?.Kill();
    }
}