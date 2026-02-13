using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class FloatingOnScreenStick : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    [SerializeField] private float movementRange = 120f;
    [SerializeField] private RectTransform joystickTransform;
    [SerializeField] private RectTransform circleLimit;
    [SerializeField] private bool hideOnStart = true;
    
    public Vector2 Input { get; private set; }
    
    private Vector2 startPos;
    private Vector2 pointerDownPos;
    
    private void Awake()
    {
        if (hideOnStart)
            HideJoystick();
    }
    
    private void Start()
    {
        startPos = ((RectTransform)transform).anchoredPosition;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData == null)
            throw new ArgumentNullException(nameof(eventData));

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            (RectTransform)transform, 
            eventData.position, 
            eventData.pressEventCamera, 
            out pointerDownPos);
        
        joystickTransform.anchoredPosition = pointerDownPos;
        circleLimit.anchoredPosition = pointerDownPos;
        
        ShowJoystick();
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (eventData == null)
            throw new ArgumentNullException(nameof(eventData));

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            (RectTransform)transform, 
            eventData.position, 
            eventData.pressEventCamera, 
            out Vector2 dragPos);
        
        var delta = dragPos - pointerDownPos;
        delta = Vector2.ClampMagnitude(delta, movementRange);
        
        joystickTransform.anchoredPosition = pointerDownPos + delta;
        Input = delta / movementRange;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        ResetJoystick();
        HideJoystick();
    }

    private void OnDisable()
    {
        ResetJoystick();
        HideJoystick();
    }

    private void ResetJoystick()
    {
        joystickTransform.anchoredPosition = startPos;
        Input = Vector2.zero;
    }

    private void ShowJoystick()
    {
        joystickTransform.gameObject.SetActive(true);
        circleLimit.gameObject.SetActive(true);
    }

    private void HideJoystick()
    {
        joystickTransform.gameObject.SetActive(false);
        circleLimit.gameObject.SetActive(false);
    }
}