using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "InAppPurchaseData", menuName = "Config/InApp Purchase Data")]
public class InAppPurchaseData : ScriptableObject
{
    [System.Serializable]
    public class PurchaseItem
    {
        public string id;
        public string saleId;
        public PurchaseType type;
    }

    public enum PurchaseType
    {
        RemoveAds,
        Gold10000,
        RemoveAdsGold50k,
    }
    public PurchaseItem[] products;
    public PurchaseItem GetItemByType(PurchaseType type)
    {
        return products.FirstOrDefault(p => p.type == type);
    }
    public string GetProductId(PurchaseType type)
    {
        var item = GetItemByType(type);
        return item != null ? item.id : string.Empty;
    }
    
    public string GetSaleId(PurchaseType type)
    {
        var item = GetItemByType(type);
        return item != null && !string.IsNullOrEmpty(item.saleId) ? item.saleId : string.Empty;
    }
}