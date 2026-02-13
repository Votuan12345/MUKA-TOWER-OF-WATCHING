using UnityEngine;
using UnityEngine.EventSystems;

public class LookPad : MonoBehaviour, IPointerDownHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private float sensitivity = 0.125f; // Thay thế cho magic number /8
    
    public Vector2 LookInput { get; private set; }
    public bool IsPressed { get; private set; }
    
    private Vector2 previousPosition;
    private Vector2 currentDelta;
    
    private void Update()
    {
        if (Time.deltaTime == 0)
        {
            return;
        }
        
        LookInput = (currentDelta / Time.deltaTime) * sensitivity * Time.deltaTime;
        currentDelta = Vector2.zero;
    }
    
    public void OnPointerDown(PointerEventData eventData)
    {
        IsPressed = true;
        previousPosition = eventData.position;
        currentDelta = Vector2.zero;
    }
    
    public void OnDrag(PointerEventData eventData)
    {
        currentDelta = eventData.position - previousPosition;
        previousPosition = eventData.position;
    }
    
    public void OnEndDrag(PointerEventData eventData)
    {
        IsPressed = false;
        LookInput = Vector2.zero;
        currentDelta = Vector2.zero;
    }
}