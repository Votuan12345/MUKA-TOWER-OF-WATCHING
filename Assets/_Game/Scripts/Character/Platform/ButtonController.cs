// ButtonController.cs
using UnityEngine;

public class ButtonController : MonoBehaviour
{
    [SerializeField] private bool isIncreaseButton = true; 
    [SerializeField] private float pressDepth = 0.1f;
    [SerializeField] private float pressSpeed = 5f;
    [SerializeField] private float holdDelay = 0.5f;      
    [SerializeField] private float holdInterval = 0.4f;
    [SerializeField] private RopeAutoRotating rope;

    private float originalY;
    private float targetY;
    private bool isHolding;
    private float holdTimer;
    private bool holdRepeatStarted;

    private void Start()
    {
        originalY = transform.localPosition.y;
        targetY = originalY;
    }

    private void Update()
    {
        // Animate button press
        var pos = transform.localPosition;
        pos.y = Mathf.Lerp(pos.y, targetY, Time.deltaTime * pressSpeed);
        transform.localPosition = pos;

        // Hold logic
        if (isHolding)
        {
            holdTimer += Time.deltaTime;

            if (!holdRepeatStarted && holdTimer >= holdDelay)
            {
                holdRepeatStarted = true;
                holdTimer = 0f;
                TriggerAction();
            }
            else if (holdRepeatStarted && holdTimer >= holdInterval)
            {
                holdTimer = 0f;
                TriggerAction();
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isHolding) return;

        isHolding = true;
        holdTimer = 0f;
        holdRepeatStarted = false;

        targetY = originalY - pressDepth;
        AudioManager.Ins.PlaySFX("ButtonActive");

        TriggerAction();
    }

    private void OnTriggerExit(Collider other)
    {
        isHolding = false;
        targetY = originalY;
    }

    private void TriggerAction()
    {
        if (isIncreaseButton)
            rope.IncreaseSpeed();
        else
            rope.DecreaseSpeed();
    }
}