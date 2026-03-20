using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class UIItemPanel : MonoBehaviour
{
    [Header("Inventory")]
    [SerializeField] private Transform inventoryParent;
    [SerializeField] private ItemSlot inventorySlotPrefab;
    [SerializeField] private RectTransform inventoryPanel;
    [SerializeField] private RectTransform quickSlotsPanel;
    [Header("Buttons")]
    [SerializeField] private GameObject expandButton;
    [SerializeField] private GameObject closeButton;
    
    [Header("Animation")]
    [SerializeField] private CanvasGroup inventoryCanvasGroup;
    private List<ItemSlot> quickSlots = new List<ItemSlot>();
    private List<ItemSlot> inventorySlots = new List<ItemSlot>();
    private List<ItemData> quickSlotItems = new List<ItemData>();
    private bool isInventoryOpen;
    
    #region Lifecycle
    
    private void Start()
    {
        // Subscribe to manager
        if (ItemManager.Ins != null)
        {
            ItemManager.Ins.OnItemsChanged += OnItemsChanged;
            ItemManager.Ins.OnItemActivated += OnItemActivated;
        }
        
        // Initial load
        LoadItemsToUI();
        
        // Setup buttons
        expandButton.GetComponent<UnityEngine.UI.Button>().onClick.AddListener(OpenInventory);
        closeButton.GetComponent<UnityEngine.UI.Button>().onClick.AddListener(CloseInventory);
        
        CloseInventory();
        expandButton.gameObject.SetActive(quickSlots.Count > 0);
    }
    
    private void OnDestroy()
    {
        if (ItemManager.Ins != null)
        {
            ItemManager.Ins.OnItemsChanged -= OnItemsChanged;
            ItemManager.Ins.OnItemActivated -= OnItemActivated;
        }
    }
    
    #endregion
    
    #region Setup
    
    private void LoadItemsToUI()
    {
        var ownedItems = ItemManager.Ins?.GetOwnedItems();
        if (ownedItems == null) return;
        
        // Clear old slots
        ClearAllSlots();
        
        quickSlotItems.Clear();
        
        // Fill quick slots first (maximum 6)
        int quickSlotCount = Mathf.Min(6, ownedItems.Count);
        for (int i = 0; i < quickSlotCount; i++)
        {
            var slot = Instantiate(inventorySlotPrefab, quickSlotsPanel);
            quickSlotItems.Add(ownedItems[i]);
            slot.Setup(ownedItems[i], OnQuickSlotClicked, OnSlotsSwapped);
            quickSlots.Add(slot);
        }
        
        // Rest goes to inventory
        for (int i = quickSlotCount; i < ownedItems.Count; i++)
        {
            var slot = Instantiate(inventorySlotPrefab, inventoryParent);
            slot.Setup(ownedItems[i], OnInventorySlotClicked, OnSlotsSwapped);
            inventorySlots.Add(slot);
        }
        
        expandButton.gameObject.SetActive(quickSlots.Count > 0);
    }
    
    private void ClearAllSlots()
    {
        foreach (var slot in quickSlots)
        {
            if (slot != null)
                Destroy(slot.gameObject);
        }
        quickSlots.Clear();
        
        foreach (var slot in inventorySlots)
        {
            if (slot != null)
                Destroy(slot.gameObject);
        }
        inventorySlots.Clear();
    }
    
    #endregion
    
    #region Inventory Toggle
    
    private void OpenInventory()
    {
        isInventoryOpen = true;
        expandButton.SetActive(false);
        closeButton.SetActive(true);
        inventoryPanel.gameObject.SetActive(true);
    }
    
    private void CloseInventory()
    {
        isInventoryOpen = false;
        expandButton.SetActive(true);
        closeButton.SetActive(false);
        inventoryPanel.gameObject.SetActive(false);
    }
    
    #endregion
    
    #region Slot Interactions
    
    private void OnQuickSlotClicked(ItemSlot slot)
    {
        var item = slot.GetItem();
        
        Debug.Log("OnQuickSlotClicked");
        if (item != null)
        {
            if (ItemManager.Ins?.GetActiveItem() == item)
            {
                ItemManager.Ins?.DeactivateItem();
                slot.Refresh();

            }
            else
            {
                ItemManager.Ins?.ActivateItem(item);
            }
        }
    }
    
    private void OnInventorySlotClicked(ItemSlot slot)
    {
        var item = slot.GetItem();
        Debug.Log("OnInventorySlotClicked");
        if (item != null)
        {
            if (ItemManager.Ins?.GetActiveItem() == item)
            {
                ItemManager.Ins?.DeactivateItem();
                slot.Refresh();
            }
            else
            {
                ItemManager.Ins?.ActivateItem(item);
            }
        }
    }
    
    // private void OnSlotsSwapped(ItemSlot targetSlot, ItemSlot draggedSlot)
    // {
    //     int targetIndex = quickSlots.IndexOf(targetSlot);
    //     int draggedIndex = quickSlots.IndexOf(draggedSlot);
    //     
    //     // Chỉ cho phép swap trong quick slots
    //     if (targetIndex >= 0 && draggedIndex >= 0 && 
    //         targetIndex < quickSlotItems.Count && draggedIndex < quickSlotItems.Count)
    //     {
    //         // Swap items in list
    //         var temp = quickSlotItems[targetIndex];
    //         quickSlotItems[targetIndex] = quickSlotItems[draggedIndex];
    //         quickSlotItems[draggedIndex] = temp;
    //         
    //         // Refresh UI
    //         RefreshQuickSlots();
    //     }
    // }
    private void OnSlotsSwapped(ItemSlot targetSlot, ItemSlot draggedSlot)
{
    var targetItem = targetSlot.GetItem();
    var draggedItem = draggedSlot.GetItem();

    if (targetItem == null || draggedItem == null) return;

    // Tìm vị trí trong quick/inventory
    int targetQuickIndex = quickSlots.IndexOf(targetSlot);
    int draggedQuickIndex = quickSlots.IndexOf(draggedSlot);

    int targetInventoryIndex = inventorySlots.IndexOf(targetSlot);
    int draggedInventoryIndex = inventorySlots.IndexOf(draggedSlot);

    // Swap giữa hai quick slots
    if (targetQuickIndex >= 0 && draggedQuickIndex >= 0)
    {
        (quickSlotItems[targetQuickIndex], quickSlotItems[draggedQuickIndex]) = 
            (quickSlotItems[draggedQuickIndex], quickSlotItems[targetQuickIndex]);
    }
    // Swap từ quick slot sang inventory
    else if (draggedQuickIndex >= 0 && targetInventoryIndex >= 0)
    {
        // Remove khỏi quick
        var itemToMove = quickSlotItems[draggedQuickIndex];
        quickSlotItems.RemoveAt(draggedQuickIndex);

        // Swap vào inventory
        inventorySlots[targetInventoryIndex].Setup(itemToMove, OnInventorySlotClicked, OnSlotsSwapped);

        // Kéo item từ inventory sang quick (nếu đang có)
        if (targetItem != null)
        {
            quickSlotItems.Insert(draggedQuickIndex, targetItem);
        }

        // Nếu slot kéo sang không có item, chèn null (để giữ đúng vị trí)
        else
        {
            quickSlotItems.Insert(draggedQuickIndex, null);
        }
    }
    // Swap từ inventory sang quick slot
    else if (draggedInventoryIndex >= 0 && targetQuickIndex >= 0)
    {
        var itemToMove = inventorySlots[draggedInventoryIndex].GetItem();
        if (itemToMove == null) return;

        // Lấy item trong quick bị thay
        var replacedItem = quickSlotItems[targetQuickIndex];

        // Gán item kéo sang vào quick slot
        quickSlotItems[targetQuickIndex] = itemToMove;

        // Gán item bị thay về inventory slot cũ
        inventorySlots[draggedInventoryIndex].Setup(replacedItem, OnInventorySlotClicked, OnSlotsSwapped);
    }

    RefreshQuickSlots();
}

    #endregion
    
    #region Manager Events
    
    private void OnItemsChanged(List<ItemData> items)
    {
        LoadItemsToUI();
    }
    
    private void OnItemActivated(ItemData item)
    {
        // Update all slots to show active state - với null check
        foreach (var slot in quickSlots)
        {
            if (slot != null)
                slot.Refresh();
        }
        
        foreach (var slot in inventorySlots)
        {
            if (slot != null)
                slot.Refresh();
        }
    }
    
    #endregion
    
    #region Helpers
    
    private void RefreshQuickSlots()
    {
        for (int i = 0; i < quickSlots.Count; i++)
        {
            if (quickSlots[i] != null && i < quickSlotItems.Count)
            {
                quickSlots[i].Setup(quickSlotItems[i], OnQuickSlotClicked, OnSlotsSwapped);
            }
        }
    }

    public void DeActiveCurrentItem()
    {
        ItemManager.Ins?.DeactivateItem();
        RefreshQuickSlots();
    }
    #endregion
}