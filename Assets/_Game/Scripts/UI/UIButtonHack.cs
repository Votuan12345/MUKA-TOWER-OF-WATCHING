using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIButtonHack : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private ItemData item;
    [SerializeField] private RewardSO rewardSO;

    private string SaveKey => $"AD_{rewardSO.rewardName}";
    private void Start()
    {
        if(button == null)
        {
            button = GetComponent<Button>();
        }

        button?.onClick.AddListener(OnClickButton);
    }

    private void OnClickButton()
    {
        rewardSO.Grant();

        SaveProgress();
        if (item != null)
        {
            if (ItemManager.Ins?.GetActiveItem() == item)
            {
                ItemManager.Ins?.DeactivateItem();
            }
            else
            {
                ItemManager.Ins?.ActivateItem(item);
            }
        }
    }

    private void SaveProgress()
    {
        ES3.Save(SaveKey, 1);
    }
}
