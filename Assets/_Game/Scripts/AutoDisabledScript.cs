using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Febucci.UI;
using UnityEngine;

public class AutoDisabledScript : MonoBehaviour
{
    [SerializeField] private MonoBehaviour disableScript;
    [SerializeField] private float delay;

    private void Start()
    {
        DOVirtual.DelayedCall(delay, () => disableScript.enabled = false);
    }
}
