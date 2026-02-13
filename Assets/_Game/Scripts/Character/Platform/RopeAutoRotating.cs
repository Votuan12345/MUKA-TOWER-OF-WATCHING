using System;
using UnityEngine;

public class RopeAutoRotating : MonoBehaviour
{
    [SerializeField] private float normalSpeed = 180f; 
    [SerializeField] private float fastSpeed = 720f;
    
    private float currentSpeed;

    private void Start()
    {
        currentSpeed = normalSpeed;
    }

    private void Update()
    {
        transform.Rotate(0, 0, currentSpeed * Time.deltaTime);
    }

    public void IncreaseSpeed() => currentSpeed = fastSpeed;
    public void ResetSpeed() => currentSpeed = normalSpeed;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<ICharacterIdentity>(out var character))
        {
            if (!character.IsKnocked)
            {
                Vector3 hitPoint = other.ClosestPoint(transform.position);
                Vector3 knockDir = Mathf.Sign(other.transform.position.x - transform.position.x) * Vector3.right;

                character.TakeDamage(knockDir, 30);
            }
        }
    }

}