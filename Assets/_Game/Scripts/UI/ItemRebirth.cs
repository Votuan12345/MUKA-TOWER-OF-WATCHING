using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemRebirth : MonoBehaviour
{
    [SerializeField] private Image itemIcon;
    [SerializeField] private TMP_Text quantityText;
    private SORebirthLevelData.RebirthItemRequired _rebirthItemRequired;

    public void Setup(SORebirthLevelData.RebirthItemRequired rebirthItemRequired)
    {
        _rebirthItemRequired = rebirthItemRequired;
        itemIcon.sprite = rebirthItemRequired.itemData.icon;
        UpdateQuantity();
    }

    public void UpdateQuantity()
    {
        bool hasItem = ItemManager.Ins.GetOwnedItems().Contains(_rebirthItemRequired.itemData);
        quantityText.text = hasItem ? "1/1" : "0/1";
        quantityText.color = hasItem ? Color.green : Color.red;
    }
}