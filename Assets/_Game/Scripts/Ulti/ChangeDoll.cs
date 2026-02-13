using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ChangeDoll : MonoBehaviour
{
    [SerializeField] private GameObject doll1;
    [SerializeField] private GameObject doll2;
    private bool current;
    private void OnEnable()
    {
        this.Subscribe<ChangeDoll>(OnSkinChanged);
    }

    void OnSkinChanged(ChangeDoll obj)
    {
        doll1.SetActive(current);
        doll2.SetActive(!current);
        current = !current;
    }
    private void OnDisable()
    {
        this.Unsubscribe<ChangeDoll>(OnSkinChanged);
    }
}
