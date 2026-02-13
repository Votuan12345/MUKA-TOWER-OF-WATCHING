using System;
using NHT;
using TMPro;
using UnityEngine;

public class TriggerSkin : MonoBehaviour
{
    [SerializeField] private SOCharacterSkin soCharacterSkin;
    [SerializeField] private TMP_Text text;
    [SerializeField] private int count = 1;
    private int currentCount = 0;

    private void Awake()
    {
        currentCount = ES3.Load<int>("AD_"+ soCharacterSkin.skinType, 0);
        text.text = $"{currentCount} / {count}";
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out NHTCharacterController characterController))
        {
            CustomManagerAds.Ins.OpenReward(() =>
            {
                
                currentCount += 1;
                if (currentCount == count)
                {
                    currentCount = 0;
                    DataManager.Ins.SetSkinUnlocked(soCharacterSkin, true);
                    DataManager.Ins.SetSkinEquipped(soCharacterSkin);
                    this.Publish(soCharacterSkin);
                    AudioManager.Ins.Play("EndReward");
                }
                text.text = $"{currentCount} / {count}";
                ES3.Save<int>("AD_"+ soCharacterSkin.skinType, 0);
            });
        }
    }
}