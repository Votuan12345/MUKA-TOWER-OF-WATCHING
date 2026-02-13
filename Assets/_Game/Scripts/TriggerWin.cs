using System;
using System.Collections;
using System.Collections.Generic;
using NHT;
using UnityEngine;

public class TriggerWin : MonoBehaviour
{
    [SerializeField] private Transform text;

    private void OnEnable()
    {
        WorldCameraFollowManager.Ins.Register(text);
    }

    private void OnDisable()
    {
        WorldCameraFollowManager.Ins.Unregister(text);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out NHTCharacterController nHTCharacterController))
        {
            UIManager.Ins.OpenUI<UIWin>();
        }
    }
}
