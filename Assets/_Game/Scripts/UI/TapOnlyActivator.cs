using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TapOnlyActivator : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    public float maxTapMovement = 10f;

    private bool isPointerDown = false;
    private Vector2 pointerDownPos;
    private bool movedTooMuch = false;

    public delegate void OnTapAction();
    public event OnTapAction OnTap;

    public void OnPointerDown(PointerEventData eventData)
    {
        isPointerDown = true;
        movedTooMuch = false;
        pointerDownPos = eventData.position;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isPointerDown) return;
        if (Vector2.Distance(eventData.position, pointerDownPos) > maxTapMovement)
        {
            movedTooMuch = true;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (isPointerDown && !movedTooMuch)
        {
            ///Debug.Log("Tapped!");
            OnTap?.Invoke(); 
        }

        isPointerDown = false;
        movedTooMuch = false;
    }
}