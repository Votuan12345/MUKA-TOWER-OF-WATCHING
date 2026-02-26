using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskCategory("Custom/Combat")]
    [TaskDescription("Detects nearby ICharacterIdentity targets within attack range")]
    public class DetectNearbyTarget : Action
    {
        [SerializeField] private SharedFloat detectionRadius = 10f;
        [SerializeField] private LayerMask targetLayer;
        [SharedRequired]
        [SerializeField] private AIEntity aiEntity;
        

        public override TaskStatus OnUpdate()
        {
            var colliders = Physics.OverlapSphere(transform.position, detectionRadius.Value, targetLayer);
            
            Transform closestTarget = null;
            float closestDistance = float.MaxValue;

            foreach (var col in colliders)
            {
                if (col.transform == transform) continue;

                //var identity = col.GetComponentInParent<ICharacterIdentity>();
                var identity = col.GetComponent<ICharacterIdentity>();
                //Debug.Log(identity.GetTransform().name);
                if (identity == null) continue;
                //Debug.Log("Oke now finding");
                if (identity.IsKnocked || identity.IsInvincible) continue;
                
                float distance = Vector3.Distance(transform.position, col.transform.position);
                //Debug.Log("Oke now finding not null");
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestTarget = col.transform;
                }
            }

            if (closestTarget != null)
            {
                aiEntity.target = closestTarget;
                return TaskStatus.Success;
            }

            aiEntity.target = null;
            return TaskStatus.Failure;
        }
        
    }
}