// InAppPurchaseManager.cs

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;

public class InAppPurchaseManager : Singleton<InAppPurchaseManager>, IDetailedStoreListener
{
    [SerializeField] private InAppPurchaseData purchaseData;
    private IStoreController storeController;
    private Dictionary<string, InAppPurchaseData.PurchaseItem> productMap;
    private Dictionary<string, string> priceMap;
    public Action<InAppPurchaseData.PurchaseItem> onPurchased;
    void Awake()
    {
        InitializeProductMap();
        InitializePurchasing();
    }

    private void InitializeProductMap()
    {
        productMap = new Dictionary<string, InAppPurchaseData.PurchaseItem>();
        foreach (var product in purchaseData.products)
        {
            productMap[product.id] = product;
            if (!string.IsNullOrEmpty(product.saleId))
                productMap[product.saleId] = product;
        }
    }

    void InitializePurchasing()
    {
        var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());

        foreach (var product in purchaseData.products)
        {
            builder.AddProduct(product.id, ProductType.Consumable);
            if (!string.IsNullOrEmpty(product.saleId))
                builder.AddProduct(product.saleId, ProductType.Consumable);
        }

        UnityPurchasing.Initialize(this, builder);
    }

    public void BuyProduct(string productId)
    {
        storeController?.InitiatePurchase(productId);
    }

    public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
    {
        storeController = controller;
        CachePrices();
        Debug.Log("In-App Purchasing successfully initialized");
    }

    public void OnInitializeFailed(InitializationFailureReason error)
    {
        Debug.LogError($"Purchasing initialization failed: {error}");
    }

    public void OnInitializeFailed(InitializationFailureReason error, string message = null)
    {
        Debug.LogError($"Purchasing failed: {error}. {message}");
    }

    public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
    {
        var productId = args.purchasedProduct.definition.id;
        if (!productMap.TryGetValue(productId, out var purchaseItem))
            return PurchaseProcessingResult.Complete;

        ProcessProductPurchase(purchaseItem);
        return PurchaseProcessingResult.Complete;
    }

    private void ProcessProductPurchase(InAppPurchaseData.PurchaseItem purchaseItem)
    {
        onPurchased?.Invoke(purchaseItem);
    }
    

    public void OnPurchaseFailed(Product product, PurchaseFailureDescription failureDescription)
    {
        Debug.LogWarning($"Purchase failed: {product.definition.id} - {failureDescription.reason}");
    }

    public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
    {
        Debug.LogWarning($"Purchase failed: {product.definition.id} - {failureReason}");
    }

    public void CachePrices()
    {
        priceMap = new Dictionary<string, string>();
        foreach (var p in storeController.products.all)
        {
            priceMap[p.definition.id] = p.metadata.localizedPriceString;
        }
    }
    
    public string GetCachedPrice(string productId)
    {
        if (priceMap != null && priceMap.TryGetValue(productId, out var price))
            return price;
        return string.Empty;
    }
}
