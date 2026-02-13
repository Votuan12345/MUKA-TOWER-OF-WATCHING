using System.Collections;
using System.Collections.Generic;
using MoreMountains.NiceVibrations;
using UnityEngine;
using UnityEngine.UI;

public class UIButton : Button
{
    public override void OnPointerDown(UnityEngine.EventSystems.PointerEventData eventData)
    {
        if (IsActive() && IsInteractable())
        {
            AudioManager.Ins.PlayUI("Button");
            MMVibrationManager.Haptic(HapticTypes.LightImpact);
        }

        base.OnPointerDown(eventData);
    }
}