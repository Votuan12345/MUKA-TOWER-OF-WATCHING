using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class RopeAutoRotating : MonoBehaviour
{
    [FormerlySerializedAs("normalSpeed")] [SerializeField] private float minSpeed = 45f; 
    [FormerlySerializedAs("fastSpeed")] [SerializeField] private float maxSpeed = 90f;
    [SerializeField] private TextMeshPro speedText;
    
    private float currentSpeed;
    private float rateSpeed;
    
    private void Start()
    {
        rateSpeed = (maxSpeed - minSpeed) / 5f;
        
        ResetSpeed();
    }

    private void Update()
    {
        transform.Rotate(0, 0, currentSpeed * Time.deltaTime);
    }

    public void IncreaseSpeed()
    {
        currentSpeed = Mathf.Clamp(currentSpeed + rateSpeed, minSpeed, maxSpeed);
        SetSpeedText();
    }

    public void DecreaseSpeed()
    {
        currentSpeed = Mathf.Clamp(currentSpeed - rateSpeed, minSpeed, maxSpeed);
        SetSpeedText();
    }

    public void ResetSpeed()
    {
        currentSpeed = minSpeed;
        SetSpeedText();
    }

    private void SetSpeedText()
    {
        float normalized = (currentSpeed - minSpeed) / (maxSpeed - minSpeed); // 0.0 -> 1.0
        int level = Mathf.RoundToInt(normalized * 4f) + 1;                    // 1 -> 5
        speedText.SetText(level.ToString());
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<ICharacterIdentity>(out var character))
        {
            if (!character.IsKnocked && !character.IsInvincible)
            {
                Vector3 hitPoint = other.ClosestPoint(transform.position);
                Vector3 knockDir = Mathf.Sign(other.transform.position.x - transform.position.x) * Vector3.right;

                character.TakeDamage(knockDir, 30);
            }
        }
    }
    
    [Button("Check Speed")]
    void CheckSpeed()
    {
        Debug.Log($"Current Speed: {currentSpeed}");
    }
    
    [Button("Reset Speed")]
    void ResetSpeed(float speed)
    {
        currentSpeed = speed;
    }
}