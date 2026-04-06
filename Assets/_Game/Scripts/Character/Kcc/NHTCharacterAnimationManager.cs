using System;
using DG.Tweening;
using UnityEngine;
using System.Collections.Generic;
using Sirenix.OdinInspector;

namespace NHT
{
    public class NHTCharacterAnimationManager : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private float defaultForceAmount = 500f;
        [SerializeField] private ParticleSystem smokePrefab;

        [SerializeField] private ParticleSystem smokeland;

        [SerializeField] private GameObject buffInvincibleEffect;

        [SerializeField] private GameObject teleSmokeEffect;
        [SerializeField] private GameObject jetPackOb;
        [SerializeField] private GameObject gravityOb;
        [SerializeField] private GameObject bloodFX;
        [SerializeField] private GameObject bloodAreaFX;
        
        // Cache rigidbodies
        private List<Rigidbody> validRigidbodies = new List<Rigidbody>();
        private Rigidbody mainRigidbody;
        private int rigidbodyCount;
        
        public bool IsFalling { get; private set; }
        
        // Animation parameter names
        public static readonly int SpeedParam = Animator.StringToHash("Speed");
        public static readonly int IsGroundedParam = Animator.StringToHash("IsGrounded");
        public static readonly int JumpTrigger = Animator.StringToHash("Jump");
        public static readonly int FallTrigger = Animator.StringToHash("Fall");
        public static readonly int LandTrigger = Animator.StringToHash("Land");
        public static readonly int AttackTrigger = Animator.StringToHash("Attack");
        public static readonly int DeadTrigger = Animator.StringToHash("Dead");
        public static readonly int LadderBool = Animator.StringToHash("Ladder");
        public static readonly int LadderSpeed = Animator.StringToHash("LadderSpeed");
        //public static readonly int Throw = Animator.StringToHash("Throw");
        
        public void Initialize()
        {
            if (animator == null)
                animator = GetComponent<Animator>();

            // Cache rigidbodies for ragdoll
            CacheRigidbodies();
            SetAllRigidbodiesKinematic(true);
        }

        private void OnEnable()
        {
            if(smokePrefab.gameObject != null)
                smokePrefab.gameObject.SetActive(false);
            
            if(teleSmokeEffect != null)
                teleSmokeEffect.gameObject.SetActive(false);
        }

        private void CacheRigidbodies()
        {
            Rigidbody[] allRigidbodies = GetComponentsInChildren<Rigidbody>(true);
            validRigidbodies.Clear();

            foreach (var rb in allRigidbodies)
            {
                // rb.gameObject.tag = "Player";
                if (rb != null && rb.name != "Table")
                    validRigidbodies.Add(rb);
            }

            rigidbodyCount = validRigidbodies.Count;
            mainRigidbody = GetComponent<Rigidbody>() ?? (rigidbodyCount > 0 ? validRigidbodies[0] : null);
        }

        public void UpdateAnimation(Vector3 velocity, bool isGrounded)
        {
            // Basic parameters
            float speed = new Vector3(velocity.x, 0, velocity.z).magnitude;

            animator.SetFloat(SpeedParam, speed);
            animator.SetBool(IsGroundedParam, isGrounded);
            if (isGrounded)
            {
                if(smokePrefab== null) return;
                //
                smokePrefab.gameObject.SetActive(true);
            }
            else
            {
                if(smokePrefab== null) return;
                //
                smokePrefab.gameObject.SetActive(false);
            }
        }

        public void OnJump()
        {
            // animator.SetTrigger(JumpTrigger);
            if (!animator.GetBool("IsJumping"))
            {
                animator.SetBool("IsJumping", true);
            }
        }
        public void OnLand()
        {
            animator.SetTrigger(LandTrigger);
            OnFalling();
            if(smokeland)
                smokeland.Play();
        }
        public void OnFalling()
        {
            // animator.SetTrigger(FallTrigger);
            animator.SetBool("IsJumping", false);

        }
        public void ChangeAttackState()
        {
            ChangeLayerWeight(1, 2);
            animator.SetTrigger(AttackTrigger);
            DOVirtual.DelayedCall(0.8f, () => ChangeLayerWeight(0, 2));
        }

        public void ChangeCarryState(bool isCarrying)
        {
            ChangeLayerWeight(isCarrying ? 1 : 0, 1);
        }

        public void ChangeLadderState(bool isLadder)
        {
            animator.SetBool(LadderBool, isLadder);
        }

        public void UpdateLadderSpeed(float speed)
        {
            animator.SetFloat(LadderSpeed, speed*1.5f);
        }
        public void ChangeHandUpState(bool isHandUp)
        {
            ChangeLayerWeight(isHandUp ? 1 : 0, 3);

            // if (!isHandUp)
            // {
            //     animator.SetBool(Throw, false);
            // }
        }

        private void ChangeLayerWeight(int weight, int layerName)
        {
            animator.SetLayerWeight(layerName, weight);
        }

        // ===== RAGDOLL SYSTEM =====
        // Luu y
        public void PlayFalling(bool value)
        {
            if (animator)
                animator.enabled = !value;
            animator.SetFloat(SpeedParam, 0);
            animator.SetBool(IsGroundedParam, true);
        }

        public void SetAllRigidbodiesKinematic(bool isKinematic)
        {
            for (int i = 0; i < rigidbodyCount; i++)
            {
                validRigidbodies[i].isKinematic = isKinematic;
            }
        }

        public void ApplyKnockbackForce(Vector3 attackerPosition, float forceAmount = 0f)
        {
            AudioManager.Ins.PlaySFX("Attack");
            if (forceAmount <= 0f)
                forceAmount = defaultForceAmount;

            Vector3 baseForceDirection = (transform.position - attackerPosition).normalized;
            baseForceDirection += Vector3.up * 0.8f;
            baseForceDirection.Normalize();

            if (mainRigidbody && !mainRigidbody.isKinematic)
            {
                mainRigidbody.AddForce(baseForceDirection * forceAmount * 1.5f, ForceMode.Impulse);
            }

            for (int i = 0; i < rigidbodyCount; i++)
            {
                var rb = validRigidbodies[i];
                if (rb.isKinematic || rb == mainRigidbody) continue;

                Vector3 finalForce = baseForceDirection * forceAmount * 0.6f;
                rb.AddForce(finalForce, ForceMode.Impulse);
            }
        }

        public void ResetAllVelocities()
        {
            for (int i = 0; i < rigidbodyCount; i++)
            {
                var rb = validRigidbodies[i];
                rb.velocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
        }

        public bool IsRagdollStopped(float threshold = 5f)
        {
            float thresholdSqr = threshold * threshold;

            for (int i = 0; i < rigidbodyCount; i++)
            {
                var rb = validRigidbodies[i];
                if (rb.isKinematic) continue;

                if (rb.velocity.sqrMagnitude > thresholdSqr ||
                    rb.angularVelocity.sqrMagnitude > thresholdSqr)
                    return false;
            }

            return true;
        }

        public void ShowBuffInvincibleEffect(bool show)
        {
            if(buffInvincibleEffect == null) return;
            
            if (buffInvincibleEffect.activeSelf != show)
            {
                buffInvincibleEffect.SetActive(show);
            }
        }

        public void ShowTeleEffect(bool show)
        {
            if(teleSmokeEffect == null) return;

            if (teleSmokeEffect.activeSelf != show)
            {
                teleSmokeEffect.SetActive(show);
            }
        }

        public void ShowJetPack(bool show)
        {
            if(jetPackOb == null) return;

            if(jetPackOb.activeSelf != show)
            {
                jetPackOb.SetActive(show);
            }
        }

        public void ShowGravityBuffEffect(bool show)
        {
            if(gravityOb == null) return;
            
            if (gravityOb.activeSelf != show)
            {
                gravityOb.SetActive(show);
            }
        }

        public void ShowBloodFX()
        {
            if(bloodFX == null) return;
            
            bloodFX.SetActive(true);
        }

        public void ShowBloodAreaFX()
        {
            if (bloodAreaFX == null) return;
            
            bloodAreaFX.SetActive(true);
        }
    }
}