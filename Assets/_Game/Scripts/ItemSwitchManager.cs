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
    [SerializeField] private CheckPointManager checkPointManager;
    
    private ItemData currentItem;
    
    public ItemData CurrentItem => currentItem;
    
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
        //UIManager.Ins.GetUI<UIGamePlay>().ActiveBtn.OnTap+=ActiveItem;
        UIManager.Ins.GetUI<UIGamePlay>().AttackBtn.AddPointerDownAction(ActiveItem);
        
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
        
        if (currentItem.type != ItemType.LuckyBlock)
        {
            if (UIManager.Ins.GetUI<UIGamePlay>().HandAnimUI.activeSelf)
            {
                UIManager.Ins.GetUI<UIGamePlay>().HandAnimUI.SetActive(false);
            }
            
            if (!DataManager.Ins.GetTutAttack())
            {
                DataManager.Ins.SetTutAttack();
            }
        }
    }

    void DeactivateItem()
    {
        UIManager.Ins.GetUI<UIGamePlay>().AttackBtn.gameObject.SetActive(false);
        
        if(currentItem == null) return;
        itemControllers[currentItem].Deactivate();
        currentItem = null;
        
        if (UIManager.Ins.GetUI<UIGamePlay>().HandAnimUI.activeSelf)
        {
            UIManager.Ins.GetUI<UIGamePlay>().HandAnimUI.SetActive(false);
        }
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
        
        AudioManager.Ins.PlaySFX("Pop");
        
        if (item.type != ItemType.LuckyBlock)
        {
            if (!UIManager.Ins.GetUI<UIGamePlay>().AttackBtn.gameObject.activeSelf)
            {
                UIManager.Ins.GetUI<UIGamePlay>().AttackBtn.gameObject.SetActive(true);
            }

            if (!DataManager.Ins.GetTutAttack())
            {
                UIManager.Ins.GetUI<UIGamePlay>().HandAnimUI.SetActive(true);
            }
        }
        else
        {
            if (UIManager.Ins.GetUI<UIGamePlay>().AttackBtn.gameObject.activeSelf)
            {
                UIManager.Ins.GetUI<UIGamePlay>().AttackBtn.gameObject.SetActive(false);
            }
            
            itemControllers[currentItem].Use();
        }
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
