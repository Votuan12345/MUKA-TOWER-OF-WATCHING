using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class UIButtonToggle : Button
{
    [Header("Toggle Settings")]
    [SerializeField] private GameObject _uiOn;
    [SerializeField] private GameObject _uiOff;
    [SerializeField] private bool _isOn = true;
    
    [Header("Events")]
    public UnityEvent<bool> onToggleChanged;
    
    [System.Obsolete("Use IsOn property instead")]
    public bool IsOn 
    { 
        get => _isOn;
        set => SetState(value);
    }

    protected override void Awake()
    {
        base.Awake();
        InitializeUIElements();
        SetState(_isOn); 
    }

    public override void OnPointerDown(UnityEngine.EventSystems.PointerEventData eventData)
    {
        if (IsActive() && IsInteractable())
        {
            AudioManager.Ins.PlaySFX("ButtonPlace");
            SetState(!_isOn);
        }
        base.OnPointerDown(eventData);
    }

    private void InitializeUIElements()
    {
        if (_uiOff == null || _uiOn == null)
        {
            foreach (Transform child in transform)
            {
                switch (child.name.ToUpper())
                {
                    case "OFF":
                        _uiOff = child.gameObject;
                        break;
                    case "ON":
                        _uiOn = child.gameObject;
                        break;
                }
            }
        }

        if (_uiOff == null)
            Debug.LogWarning($"UIButtonToggle on {gameObject.name}: 'OFF' child GameObject not found!");
        
        if (_uiOn == null)
            Debug.LogWarning($"UIButtonToggle on {gameObject.name}: 'ON' child GameObject not found!");
    }

    public void SetState(bool value)
    {
        if (_isOn == value) return; // Tránh cập nhật không cần thiết

        _isOn = value;
        
        // Cập nhật UI
        if (_uiOn != null)
            _uiOn.SetActive(_isOn);
        
        if (_uiOff != null)
            _uiOff.SetActive(!_isOn);

        // Trigger event
        onToggleChanged?.Invoke(_isOn);
    }

    public void Toggle()
    {
        SetState(!_isOn);
    }

    public void SetStateWithoutEvent(bool value)
    {
        _isOn = value;
        
        if (_uiOn != null)
            _uiOn.SetActive(_isOn);
        
        if (_uiOff != null)
            _uiOff.SetActive(!_isOn);
    }

#if UNITY_EDITOR
    protected override void OnValidate()
    {
        base.OnValidate();
        if (Application.isPlaying)
        {
            SetState(_isOn);
        }
    }
#endif
}