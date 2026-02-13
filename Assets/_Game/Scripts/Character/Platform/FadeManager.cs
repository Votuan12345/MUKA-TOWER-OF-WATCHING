using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FadeManager : MonoBehaviour
{
    [System.Serializable]
    public class MaterialData
    {
        public Material instanceMaterial;
        public float originalAlpha;
    }
    
    private List<MaterialData> materialDataList = new List<MaterialData>();
    private Coroutine fadeCoroutine;
    
    void Start()
    {
        CacheMaterials();
    }
    
    private void CacheMaterials()
    {
        materialDataList.Clear();
        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        
        foreach (Renderer renderer in renderers)
        {
            Material[] sharedMaterials = renderer.sharedMaterials;
            Material[] instanceMaterials = new Material[sharedMaterials.Length];
            
            for (int i = 0; i < sharedMaterials.Length; i++)
            {
                instanceMaterials[i] = new Material(sharedMaterials[i]);
                
                MaterialData data = new MaterialData();
                data.instanceMaterial = instanceMaterials[i];
                data.originalAlpha = instanceMaterials[i].color.a;
                
                materialDataList.Add(data);
            }
            
            renderer.materials = instanceMaterials;
        }
        SetupTransparency();
    }
    
    private void SetupTransparency()
    {
        foreach (MaterialData data in materialDataList)
        {
            Material mat = data.instanceMaterial;
            
            // Setup Standard Shader cho transparency
            mat.SetFloat("_Mode", 3); // Transparent mode
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.renderQueue = 3000;
        }
    }
    
    public void FadeOut(float duration, Action onComplete = null)
    {
        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        fadeCoroutine = StartCoroutine(FadeCoroutine(1f, 0f, duration, onComplete));
    }
    
    public void FadeIn(float duration, Action onComplete = null)
    {
        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        fadeCoroutine = StartCoroutine(FadeCoroutine(0f, 1f, duration, onComplete));
    }
    
    public void FadeTo(float targetAlpha, float duration, Action onComplete = null)
    {
        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        float currentAlpha = materialDataList.Count > 0 ? materialDataList[0].instanceMaterial.color.a : 1f;
        fadeCoroutine = StartCoroutine(FadeCoroutine(currentAlpha, targetAlpha, duration, onComplete));
    }
    
    private IEnumerator FadeCoroutine(float startAlpha, float endAlpha, float duration, Action onComplete)
    {
        float elapsedTime = 0f;
        
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float currentAlpha = Mathf.Lerp(startAlpha, endAlpha, elapsedTime / duration);
            SetAlpha(currentAlpha);
            yield return null;
        }
        
        SetAlpha(endAlpha);
        fadeCoroutine = null;
        onComplete?.Invoke();
    }
    
    private void SetAlpha(float alpha)
    {
        foreach (MaterialData data in materialDataList)
        {
            Color color = data.instanceMaterial.color;
            color.a = alpha * data.originalAlpha;
            data.instanceMaterial.color = color;
        }
    }
    
    public void ResetAlpha()
    {
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
            fadeCoroutine = null;
        }
        SetAlpha(1f);
    }
    
    public bool IsFading() => fadeCoroutine != null;
    
    void OnDestroy()
    {
        foreach (MaterialData data in materialDataList)
        {
            if (data.instanceMaterial != null)
                Destroy(data.instanceMaterial);
        }
    }
}