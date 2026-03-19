using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class UIShowAds : UICanvas
{
    [SerializeField] private TMP_Text price;
    [SerializeField] private Button purchaseButton;
    [SerializeField] private Button noButton;
    [SerializeField] private RectTransform content;
    [SerializeField] private InAppPurchaseData purchaseData;

    private float originalY;
    private float originalX;
    private string removeAdsProductId;

    private void Awake()
    {
        originalY = content.anchoredPosition.y;
        originalX = content.anchoredPosition.x;

        removeAdsProductId = purchaseData.GetProductId(InAppPurchaseData.PurchaseType.RemoveAds);

        purchaseButton.onClick.AddListener(OnBuyPack);
        noButton.onClick.AddListener(ClosePopup);
        CustomManagerAds.Ins.UpdateMRecPosition();
    }
    
    public override void Open()
    {
        base.Open();
        content.DOKill();

        content.DOAnchorPosY(originalY, 0.5f)
            .From(new Vector2(originalX, Screen.height))
            .SetEase(Ease.OutBack);

        content.DOScale(1f, 0.5f)
            .From(0.8f)
            .SetEase(Ease.OutBack)
            .OnComplete(() => Time.timeScale = 0);

        transform.SetAsLastSibling();
        CustomManagerAds.Ins.OpenMRec();
    }

    private void OnBuyPack()
    {
    }

    private void ClosePopup()
    {
        CloseDirectly();
        CustomManagerAds.Ins.OpenInter("ClosePopup");
        Time.timeScale = 1;
        CustomManagerAds.Ins.CloseMRec();

    }

    private void HandlePurchase(InAppPurchaseData.PurchaseItem item)
    {
        if (item.type == InAppPurchaseData.PurchaseType.RemoveAds)
        {
            CloseDirectly();
            Time.timeScale = 1;
            CustomManagerAds.Ins.CloseMRec();
            AudioManager.Ins.PlaySFX("Reward");
        }
    }
}