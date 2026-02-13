using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NHT;
using Sirenix.OdinInspector;
using UnityEngine;
using Random = UnityEngine.Random;

public class ItemSwitchManager : MonoBehaviour
{
    [SerializeField] private SerializedDictionary<ItemData, ItemController> itemControllers = new SerializedDictionary<ItemData, ItemController>();
    [SerializeField] private NHTCharacterAnimationManager animationManager;
    private ItemData currentItem;
    private void Awake()
    {
        ItemManager.Ins.OnItemActivated += SwitchItem;
        ItemManager.Ins.OnItemDeactivated += DeactivateItem;
        foreach (var itemController in itemControllers)
        {
            itemController.Value.Initialize(itemController.Key, animationManager);
        }
        
    }

    private void Start()
    {
        UIManager.Ins.GetUI<UIGamePlay>().ActiveBtn.OnTap+=ActiveItem;
        foreach (var itemController in itemControllers)
        {
            if(itemController.Key.type == ItemType.LuckyBlock)
                ItemManager.Ins.AddItem(itemController.Key);
        }
    }

    void ActiveItem()
    {
        if(currentItem == null) return;
        itemControllers[currentItem].Use();
        
    }

    void DeactivateItem()
    {
        if(currentItem == null) return;
        itemControllers[currentItem].Deactivate();
        currentItem = null;
    }
    private void OnDestroy()
    {
        ItemManager.Ins.OnItemActivated -= SwitchItem;
        ItemManager.Ins.OnItemDeactivated -= DeactivateItem;
    }

    void SwitchItem(ItemData item)
    {
        OnDisableItem();
        OnEnableItem(item);
        currentItem = item;
    }

    private void OnEnableItem(ItemData item)
    {
        itemControllers[item].Activate();
    }

    void OnDisableItem()
    {
        if(currentItem == null) return;
        itemControllers[currentItem].Deactivate();
    }

    [Button]
    void AddRandomItem()
    {
        var Keys = itemControllers.Keys.ToList();
        ItemManager.Ins.AddItem(Keys[Random.Range(0, Keys.Count)]);
    }
}
