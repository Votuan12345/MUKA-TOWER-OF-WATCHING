using KinematicCharacterController;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Gilzoide.UpdateManager;

namespace NHT
{
    public enum ConveyorDirection
    {
        Forward,
        Backward,
        Left,
        Right
    }

    [System.Serializable]
    public struct ConveyorBeltState
    {
        public PhysicsMoverState MoverState;
        public float CurrentSpeed;
        public bool IsActive;
    }

    public class ConveyorBelt : MonoBehaviour, IMoverController, IUpdatable
    {
        [Header("Conveyor Settings")] public PhysicsMover Mover;
        public ConveyorDirection Direction = ConveyorDirection.Forward;
        public float Speed = 5f;
        public bool IsActive = true;
        public BoxCollider ConveyorCollider;
        public float DetectionHeight = 0.5f;

        [Header("Visual")] public Transform BeltSurface; // Optional: for visual animation
        public float TextureScrollSpeed = 1f;

        private Transform _transform;
        private Renderer _renderer;
        private List<NHTCharacterController> _charactersOnBelt = new List<NHTCharacterController>();
        private Vector3 _conveyorDirection;

        // For texture animation
        private Material _material;
        private Vector2 _textureOffset;

        private void OnValidate()
        {
            if (Mover == null)
            {
                Mover = gameObject.AddComponent<PhysicsMover>();
            }

            if (ConveyorCollider == null)
            {
                ConveyorCollider = gameObject.AddComponent<BoxCollider>();
                ConveyorCollider.isTrigger = true;
                ConveyorCollider.center = new Vector3(ConveyorCollider.center.x, ConveyorCollider.center.y + 0.5f,
                    ConveyorCollider.center.z);
            }
        }

        private void Start()
        {
            _transform = transform;
            Mover.MoverController = this;

            // Setup material for texture scrolling
            if (BeltSurface != null)
            {
                _renderer = BeltSurface.GetComponent<Renderer>();
                if (_renderer != null && _renderer.material != null)
                {
                    _material = _renderer.material;
                    _material.SetVector("_Tiling", new Vector4(BeltSurface.localScale.x, 1, 0 ,0));
                    _material.SetFloat("_TextureScale", 0.5f*BeltSurface.localScale.z);
                }
            }
            UpdateConveyorDirection();
        }

        private void OnEnable()
        {
            UpdateManager.Instance.Register(this);
        }

        private void OnDisable()
        {
            UpdateManager.Instance.Unregister(this);
        }
        public void ManagedUpdate()
        {
            if (IsActive)
            {
                // Animate texture scrolling
                AnimateTexture();

                // Apply force to characters on belt
                ApplyForceToCharacters();
            }
        }

        public void UpdateMovement(out Vector3 goalPosition, out Quaternion goalRotation, float deltaTime)
        {
            // Conveyor belt doesn't move itself, only affects characters
            goalPosition = _transform.position;
            goalRotation = _transform.rotation;
        }

        private void UpdateConveyorDirection()
        {
            switch (Direction)
            {
                case ConveyorDirection.Forward:
                    _conveyorDirection = _transform.forward;
                    break;
                case ConveyorDirection.Backward:
                    _conveyorDirection = -_transform.forward;
                    break;
                case ConveyorDirection.Left:
                    _conveyorDirection = -_transform.right;
                    break;
                case ConveyorDirection.Right:
                    _conveyorDirection = _transform.right;
                    break;
            }
        }

        private void ApplyForceToCharacters()
        {
            if (!IsActive || Speed <= 0f) return;
            if(_charactersOnBelt.Count == 0) return;
            //Debug.Log("Applying force to characters");
            foreach (var character in _charactersOnBelt)
            {
                if (character != null && character.CurrentCharacterState == CharacterState.Default)
                {
                    Vector3 conveyorForce = _conveyorDirection * Speed;
                    character.AddVelocity(conveyorForce * Time.deltaTime);
                }
            }
        }

        private void AnimateTexture()
        {
            if (_material == null || Speed <= 0f) return;

            _textureOffset += Vector2.right * Speed * TextureScrollSpeed * Time.deltaTime;

            if (_textureOffset.x > 1f) _textureOffset.x -= 1f;
            if (_textureOffset.x < -1f) _textureOffset.x += 1f;
            
            _material.SetVector("_Offset", _textureOffset);
        }

        private void OnTriggerEnter(Collider other)
        {
            var character = other.GetComponent<NHTCharacterController>();
            if (character != null && !_charactersOnBelt.Contains(character))
            {
                _charactersOnBelt.Add(character);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            var character = other.GetComponent<NHTCharacterController>();
            if (character != null && _charactersOnBelt.Contains(character))
            {
                _charactersOnBelt.Remove(character);
            }
        }

        // Public methods for external control
        public void SetSpeed(float newSpeed)
        {
            Speed = Mathf.Max(0f, newSpeed);
        }

        public void SetDirection(ConveyorDirection newDirection)
        {
            Direction = newDirection;
            UpdateConveyorDirection();
        }

        public void SetActive(bool active)
        {
            IsActive = active;
        }

        public void ReverseDirection()
        {
            switch (Direction)
            {
                case ConveyorDirection.Forward:
                    Direction = ConveyorDirection.Backward;
                    break;
                case ConveyorDirection.Backward:
                    Direction = ConveyorDirection.Forward;
                    break;
                case ConveyorDirection.Left:
                    Direction = ConveyorDirection.Right;
                    break;
                case ConveyorDirection.Right:
                    Direction = ConveyorDirection.Left;
                    break;
            }

            UpdateConveyorDirection();
        }

        // State management
        public ConveyorBeltState GetState()
        {
            ConveyorBeltState state = new ConveyorBeltState();
            state.MoverState = Mover.GetState();
            state.CurrentSpeed = Speed;
            state.IsActive = IsActive;
            return state;
        }

        public void ApplyState(ConveyorBeltState state)
        {
            Mover.ApplyState(state.MoverState);
            Speed = state.CurrentSpeed;
            IsActive = state.IsActive;
        }


        private void OnDrawGizmosSelected()
        {
            // Draw conveyor direction
            if (_conveyorDirection != Vector3.zero)
            {
                Gizmos.color = Color.yellow;
                Vector3 center = transform.position + Vector3.up * 0.1f;
                Gizmos.DrawRay(center, _conveyorDirection * 2f);

                // Draw arrow head
                Vector3 arrowHead = center + _conveyorDirection * 2f;
                Gizmos.DrawRay(arrowHead, Quaternion.AngleAxis(135f, Vector3.up) * _conveyorDirection * 0.5f);
                Gizmos.DrawRay(arrowHead, Quaternion.AngleAxis(-135f, Vector3.up) * _conveyorDirection * 0.5f);
            }

            // Draw detection area
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(transform.position + Vector3.up * DetectionHeight * 0.5f,
                new Vector3(transform.localScale.x, DetectionHeight, transform.localScale.z));
        }
    }
}