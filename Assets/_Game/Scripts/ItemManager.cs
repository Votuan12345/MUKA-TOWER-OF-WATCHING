using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ItemManager : Singleton<ItemManager>
{
    [SerializeField] private List<ItemData> itemDatas = new List<ItemData>();
    private List<ItemData> ownedItems = new List<ItemData>();
    private ItemData activeItem;
    // Events
    public event Action<List<ItemData>> OnItemsChanged;
    public event Action<ItemData> OnItemActivated;
    public event Action OnItemDeactivated;
    
    public event Action<ItemData> OnAddItem;
    
    private void Awake()
    {
        LoadItems();
    }
    
    #region Data Management
    
    private void LoadItems()
    {
        ownedItems.Clear();
        foreach (var item in itemDatas)
        {
            if (DataManager.Ins.GetOwnedItemData(item))
            {
                ownedItems.Add(item);
            }
        }
        OnItemsChanged?.Invoke(ownedItems);
    }
    
    public void AddItem(ItemData item)
    {
        if (!ownedItems.Contains(item))
        {
            ownedItems.Add(item);
            OnItemsChanged?.Invoke(ownedItems);
            DataManager.Ins.SetOwnedItemData(item, true);
        }
    }
    
    public void RemoveItem(ItemData item)
    {
        if (ownedItems.Remove(item))
        {
            OnItemsChanged?.Invoke(ownedItems);
            DataManager.Ins.SetOwnedItemData(item, false);
        }
    }
    
    #endregion
    
    #region Item Control
    
    public void ActivateItem(ItemData item)
    {
        if (item == null || !ownedItems.Contains(item))
            return;
            
        activeItem = item;
        OnItemActivated?.Invoke(item);
    }
    public void DeactivateItem()
    {
        if (activeItem == null) return;
        
        activeItem = null;
        OnItemDeactivated?.Invoke();
    }
    public ItemData GetActiveItem() => activeItem;
    
    public List<ItemData> GetOwnedItems() => new List<ItemData>(ownedItems);
    
    public bool IsItemActive(ItemData item) => activeItem == item;

    public bool IsOwnedItemWeapon() => ownedItems.Any(x => x.type == ItemType.Weapon);
    
    public void RemoveAllExceptFirst()
    {
        if (ownedItems.Count == 0)
            return;
        ItemData firstItem = ownedItems[0];
        if (activeItem != null && activeItem != firstItem)
        {
            DeactivateItem();
        }
        for (int i = ownedItems.Count - 1; i >= 1; i--)
        {
            DataManager.Ins.SetOwnedItemData(ownedItems[i], false);
        }
        ownedItems.Clear();
        ownedItems.Add(firstItem);
        OnItemsChanged?.Invoke(ownedItems);
        Debug.Log($"Removed all items except: {firstItem.name}");
    }
    #endregion
}