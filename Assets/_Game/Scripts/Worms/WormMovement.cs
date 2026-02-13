using UnityEngine;

public class WormMovement : MonoBehaviour
{
    [SerializeField] private float wanderSpeed = 2f;
    [SerializeField] private float chaseSpeed = 4f;
    [SerializeField] private float rotationSpeed = 5f;
    [SerializeField] private float wanderRadius = 8f;
    [SerializeField] private float targetReachDist = 1f;
    
    public Vector3 RandomTarget { get; private set; }
    private float nextWanderTime;
    
    public void StartRandomWander()
    {
        RandomTarget = GetRandomPoint();
    }
    
    public void Move(Vector3 direction, bool isChasing)
    {
        if (direction.sqrMagnitude < 0.01f) return;
        
        float speed = isChasing ? chaseSpeed : wanderSpeed;
        transform.position += direction * speed * Time.deltaTime;
        
        if (!isChasing && Vector3.Distance(transform.position, RandomTarget) < targetReachDist)
        {
            if (Time.time >= nextWanderTime)
            {
                RandomTarget = GetRandomPoint();
                nextWanderTime = Time.time + Random.Range(2f, 4f);
            }
        }
    }
    
    public void Rotate(Vector3 direction)
    {
        if (direction.sqrMagnitude < 0.01f) return;
        
        Quaternion targetRot = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
    }
    
    private Vector3 GetRandomPoint()
    {
        Vector2 random2D = Random.insideUnitCircle * wanderRadius;
        return transform.position + new Vector3(random2D.x, Random.Range(-2f, 2f), random2D.y);
    }
}