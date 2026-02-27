using System;
using System.Collections;
using System.Collections.Generic;
using System.IO.IsolatedStorage;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;

public class VanishingPlatform: MonoBehaviour
{
    private float respawnTime = 3f;
    private float fadeSpeed = 6f;
    [SerializeField] private FadeManager fadeManager;
    [SerializeField] private BoxCollider collider;
    [SerializeField] private BoxCollider baseCollider;
    [SerializeField] private bool isAutoVanishing = true;
    public bool IsPlayerOnPlatform { get; private set; }
    public bool IsDisappearing { get; private set; }

    private void OnValidate()
    {
        if (fadeManager == null)
        {
            fadeManager = gameObject.AddComponent<FadeManager>();
        }
        if (baseCollider == null)
        {
            baseCollider = GetComponent<BoxCollider>();
        }
        if (collider == null)
        {
            collider = gameObject.AddComponent<BoxCollider>();
            collider.isTrigger = true;
            collider.center = new Vector3(collider.center.x, collider.center.y + 0.5f, collider.center.z);
        }

       
    }

    private void OnTriggerEnter(Collider other)
    {
        // return; // Errror
        if(isAutoVanishing)
            SetVanishing();
    }

    public void SetVanishing()
    {
        // return; // Errror
        if (!IsDisappearing && !fadeManager.IsFading())
        {
            fadeManager.FadeOut(fadeSpeed, () =>
            {
                IsDisappearing = true;
                baseCollider.enabled = false;
                DOVirtual.DelayedCall(respawnTime, () =>
                {
                    baseCollider.enabled = true;
                    IsDisappearing = false;
                    fadeManager.ResetAlpha();
                });
            });
        }
    }

    public void SetVisible()
    {
        // return; // Errror
        baseCollider.enabled = true;
        IsDisappearing = false;
        fadeManager.ResetAlpha();
    }
    
}
