using System.Collections.Generic;
using UnityEngine;

public class MaterialTransparencyHelper
{
    private static Dictionary<Material, float> originalAlphaValues = new Dictionary<Material, float>();
    private static Dictionary<Material, int> originalRenderQueue = new Dictionary<Material, int>();
    
    public static void MakeTransparent(GameObject gameObject, float alpha = 0.5f)
    {
        Renderer[] renderers = gameObject.GetComponentsInChildren<Renderer>();
        
        foreach (Renderer renderer in renderers)
        {
            foreach (Material material in renderer.materials)
            {
                if (!originalAlphaValues.ContainsKey(material))
                {
                    if (material.HasProperty("_Color"))
                    {
                        originalAlphaValues[material] = material.color.a;
                    }
                    else if (material.HasProperty("_BaseColor")) // URP
                    {
                        originalAlphaValues[material] = material.GetColor("_BaseColor").a;
                    }
                    else
                    {
                        originalAlphaValues[material] = 1f; // Default
                    }
                    
                    originalRenderQueue[material] = material.renderQueue;
                }
                
                SetMaterialToTransparent(material);
                
                SetMaterialAlpha(material, alpha);
            }
        }
    }
    
    public static void RestoreToNormal(GameObject gameObject)
    {
        Renderer[] renderers = gameObject.GetComponentsInChildren<Renderer>();
        
        foreach (Renderer renderer in renderers)
        {
            foreach (Material material in renderer.materials)
            {
                if (originalAlphaValues.ContainsKey(material))
                {
                    SetMaterialAlpha(material, originalAlphaValues[material]);
                }
                
                if (originalRenderQueue.ContainsKey(material))
                {
                    material.renderQueue = originalRenderQueue[material];
                }
                
                if (originalAlphaValues.ContainsKey(material) && originalAlphaValues[material] >= 1f)
                {
                    SetMaterialToOpaque(material);
                }
            }
        }
        
        CleanupMaterialData(gameObject);
    }
    

    private static void SetMaterialToTransparent(Material material)
    {
        // Standard Shader
        if (material.HasProperty("_Mode"))
        {
            material.SetInt("_Mode", 3);
            material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            material.SetInt("_ZWrite", 0);
            material.DisableKeyword("_ALPHATEST_ON");
            material.EnableKeyword("_ALPHABLEND_ON");
            material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        }
        
        // URP Shader
        if (material.HasProperty("_Surface"))
        {
            material.SetFloat("_Surface", 1);
            material.SetFloat("_Blend", 0);
        }
        
        material.renderQueue = 3000; 
    }
    
    private static void SetMaterialToOpaque(Material material)
    {
        if (material.HasProperty("_Mode"))
        {
            material.SetInt("_Mode", 0); 
            material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
            material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.Zero);
            material.SetInt("_ZWrite", 1);
            material.DisableKeyword("_ALPHATEST_ON");
            material.DisableKeyword("_ALPHABLEND_ON");
            material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        }
        
        if (material.HasProperty("_Surface"))
        {
            material.SetFloat("_Surface", 0); 
        }
        
        material.renderQueue = 2000; 
    }
    
    private static void SetMaterialAlpha(Material material, float alpha)
    {
        // Standard Shader - _Color
        if (material.HasProperty("_Color"))
        {
            Color color = material.color;
            color.a = alpha;
            material.color = color;
        }
        
        // URP Shader - _BaseColor
        if (material.HasProperty("_BaseColor"))
        {
            Color baseColor = material.GetColor("_BaseColor");
            baseColor.a = alpha;
            material.SetColor("_BaseColor", baseColor);
        }
    }
    
    private static void CleanupMaterialData(GameObject gameObject)
    {
        Renderer[] renderers = gameObject.GetComponentsInChildren<Renderer>();
        
        foreach (Renderer renderer in renderers)
        {
            foreach (Material material in renderer.materials)
            {
                originalAlphaValues.Remove(material);
                originalRenderQueue.Remove(material);
            }
        }
    }
}

public static class GameObjectTransparencyExtensions
{
  
    public static void MakeTransparent(this GameObject gameObject, float alpha = 0.5f)
    {
        MaterialTransparencyHelper.MakeTransparent(gameObject, alpha);
    }

    public static void RestoreToNormal(this GameObject gameObject)
    {
        MaterialTransparencyHelper.RestoreToNormal(gameObject);
    }
}