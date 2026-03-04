using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using Gadsme;
// using Gadsme;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LoadingScreen : MonoBehaviour
{
    public Image fillImage;
     float loadingTime = 7f;
    private AsyncOperation asyncOperation;
    [SerializeField] private TextMeshProUGUI loadingText;
    private void Start()
    {
        asyncOperation = SceneManager.LoadSceneAsync("Game");

        asyncOperation.allowSceneActivation = false;

        fillImage.DOFillAmount(1f, loadingTime).OnComplete(() =>
        {
            asyncOperation.allowSceneActivation = true;
        }).OnUpdate(() =>
        {
            float progress = fillImage.fillAmount * 100;
            loadingText.text = $"Loading... {progress:0}%";
        }).SetEase(Ease.OutCubic);
        StartCoroutine(IEWait());
        GadsmeSDK.Init();
    }
    

    IEnumerator IEWait()
    {
        yield return new WaitForSeconds(loadingTime-0.1f);      
        
        if(ManagerAds.ins != null)
        {
            ManagerAds.ins.HideMRecAds();
            if (ManagerAds.ins.isMaketing)
                ManagerAds.ins.ShowAppOpenAd();
        }

    }
    
}