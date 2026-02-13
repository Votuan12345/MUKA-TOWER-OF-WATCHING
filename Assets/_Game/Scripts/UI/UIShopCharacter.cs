// UIShopCharacter.cs - Simplified with per-item unlock
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class UIShopCharacter : UICanvas
{
    [SerializeField] private Button closeBtn;
    [SerializeField] private RectTransform container;
    [SerializeField] private SOCharacterSkin[] skinData;
    [SerializeField] private ItemSkin itemSkinPrefab;
    
    private Dictionary<SOCharacterSkin, ItemSkin> skinItems = new();

    private void Awake()
    {
        closeBtn.onClick.AddListener(CloseDirectly);
        InitializeSkinItems();
    }

    private void InitializeSkinItems()
    {
        foreach (var skin in skinData)
        {
            var item = Instantiate(itemSkinPrefab, container);
            item.Initialize(skin, this);
            skinItems[skin] = item;
        }
    }

    public void OnSkinEquipped(SOCharacterSkin skin)
    {
        DataManager.Ins.SetSkinEquipped(skin);
        RefreshAllItems();
    }

    public void OnSkinUnlocked(SOCharacterSkin skin)
    {
        DataManager.Ins.SetSkinUnlocked(skin, true);
        DataManager.Ins.SetSkinEquipped(skin);
        RefreshAllItems();
        AudioManager.Ins.Play("BuyItem");
    }

    private void RefreshAllItems()
    {
        var equippedSkinType = DataManager.Ins.GetSkinEquipped();
        
        foreach (var kvp in skinItems)
        {
            bool isEquipped = kvp.Key.skinType == equippedSkinType;
            kvp.Value.UpdateDisplay(isEquipped);
        }
    }

    public override void Open()
    {
        base.Open();
        RefreshAllItems();
    }
}