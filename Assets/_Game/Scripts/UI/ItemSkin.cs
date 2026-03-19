using Firebase.Analytics;
using UnityEngine;
using UnityEngine.UI;

public class ItemSkin : MonoBehaviour
{
    [SerializeField] private GameObject selectedBorder; 
    [SerializeField] private Image skinIcon;
    [SerializeField] private Button button;
    [SerializeField] private Button unlockBtn;
    
    private SOCharacterSkin skinData;
    private UIShopCharacter shopUI;

    private void Awake()
    {
        button.onClick.AddListener(OnEquipClick);
        unlockBtn.onClick.AddListener(OnUnlockClick);
    }

    public void Initialize(SOCharacterSkin data, UIShopCharacter shop)
    {
        skinData = data;
        shopUI = shop;
        skinIcon.sprite = data.skinIcon;
        
        var equippedSkinType = DataManager.Ins.GetSkinEquipped();
        UpdateDisplay(data.skinType == equippedSkinType);
    }

    public void UpdateDisplay(bool isEquipped)
    {
        bool isUnlocked = DataManager.Ins.IsSkinUnlocked(skinData);
        
        selectedBorder.SetActive(isEquipped);
        
        unlockBtn.gameObject.SetActive(!isUnlocked);
        
        button.enabled = isUnlocked;
        
        if (isEquipped)
        {
            this.Publish(skinData);
        }
    }

    private void OnEquipClick()
    {
        if (DataManager.Ins.IsSkinUnlocked(skinData))
        {
            shopUI.OnSkinEquipped(skinData);
        }
    }

    private void OnUnlockClick()
    {
        FirebaseAnalytics.LogEvent("BTN_REWARD_SKIN_SHOP");
        
        ManagerAds.ins.ShowRewarded((x) =>
        {
            shopUI.OnSkinUnlocked(skinData);
        }, "ShopSkin");
    }
}