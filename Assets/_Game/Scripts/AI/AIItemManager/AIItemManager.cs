using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NHT;
using Sirenix.OdinInspector;
using UnityEngine;

public class AIItemManager : MonoBehaviour
{
    [SerializeField] private SerializedDictionary<ItemData, ItemController> itemControllers = new SerializedDictionary<ItemData, ItemController>();
    [SerializeField] private NHTCharacterAnimationManager animationManager;
    private ItemData currentItem;
    private void Awake()
    {
        foreach (var itemController in itemControllers)
        {
            itemController.Value.Initialize(itemController.Key, animationManager);
        }
    }

    

    public void ActiveItem()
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
    public void RandomEnableItem()
    {
        if (itemControllers == null || itemControllers.Count == 0)
        {
            Debug.LogWarning("Không có item nào trong itemControllers!");
            return;
        }

        var itemList = itemControllers.Keys.ToList();
        int randomIndex = Random.Range(0, itemList.Count);
        ItemData randomItem = itemList[randomIndex];
        if (currentItem == randomItem)
        {
            return;
        }
        SwitchItem(randomItem);
    }
}
