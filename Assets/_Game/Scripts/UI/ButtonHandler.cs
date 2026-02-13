using UnityEngine;
using UnityEngine.EventSystems; 
using System;

public class ButtonHandler : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    private Action onPointerDownAction;
    private Action onPointerUpAction; 

    public void OnPointerDown(PointerEventData eventData)
    {
        onPointerDownAction?.Invoke(); 
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        onPointerUpAction?.Invoke(); 
    }

    public void SetPointerDownAction(Action action)
    {
        onPointerDownAction = action;
    }

    public void SetPointerUpAction(Action action)
    {
        onPointerUpAction = action;
    }
    public void AddPointerDownAction(Action action)
    {
        onPointerDownAction += action; 
    }

    public void AddPointerUpAction(Action action)
    {
        onPointerUpAction += action;
    }
    public void RemovePointerDownAction(Action action)
    {
        onPointerDownAction -= action; 
    }

    public void RemovePointerUpAction(Action action)
    {
        onPointerUpAction -= action;
    }
}