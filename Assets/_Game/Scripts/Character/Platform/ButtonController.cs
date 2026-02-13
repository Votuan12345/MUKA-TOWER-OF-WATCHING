using UnityEngine;

public class ButtonController : MonoBehaviour
{
    [SerializeField] private bool isSpeedButton = true;
    [SerializeField] private float pressDepth = 0.1f;
    [SerializeField] private float pressSpeed = 5f;
    [SerializeField] private RopeAutoRotating rope;
    [SerializeField] private ButtonController otherButton;

    private float targetY;
    private float originalY;
    private bool isPressed;

    private void Start()
    {
        originalY = transform.localPosition.y;
        targetY = isSpeedButton ? originalY : originalY - pressDepth;
        
        if (!isSpeedButton)
        {
            isPressed = true;
            var pos = transform.localPosition;
            pos.y = targetY;
            transform.localPosition = pos;
        }
    }

    private void Update()
    {
        var pos = transform.localPosition;
        pos.y = Mathf.Lerp(pos.y, targetY, Time.deltaTime * pressSpeed);
        transform.localPosition = pos;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isPressed) return;

        Press();
        otherButton.Release();

        if (isSpeedButton)
            rope.IncreaseSpeed();
        else
            rope.ResetSpeed();
    }

    private void Press()
    {
        isPressed = true;
        targetY = originalY - pressDepth;
        AudioManager.Ins.PlaySFX("ButtonActive");
    }

    private void Release()
    {
        isPressed = false;
        targetY = originalY;
    }
}