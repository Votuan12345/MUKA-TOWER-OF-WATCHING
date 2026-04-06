using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using KinematicCharacterController;
using System;
using DG.Tweening;
using MoreMountains.NiceVibrations;
using Sirenix.OdinInspector;

// using MoreMountains.NiceVibrations;

namespace NHT
{
    #region Enum

    public enum CharacterState
    {
        Default,
        Knockback,
        Climbing,
        Jetpack
    }

    public enum ClimbingState
    {
        Anchoring,
        Climbing,
        DeAnchoring
    }

    public enum OrientationMethod
    {
        TowardsCamera,
        TowardsMovement,
    }

    public struct PlayerCharacterInputs
    {
        public float MoveAxisForward;
        public float MoveAxisRight;
        public Quaternion CameraRotation;
        public bool JumpDown;
        public bool CrouchDown;
        public bool CrouchUp;
        public bool JetpackHeld;
    }

    public struct AICharacterInputs
    {
        public Vector3 MoveVector;
        public Vector3 LookVector;
    }

    public enum BonusOrientationMethod
    {
        None,
        TowardsGravity,
        TowardsGroundSlopeAndGravity,
    }

    #endregion

    public class NHTCharacterController : MonoBehaviour, ICharacterController, ICharacterIdentity
    {
        public KinematicCharacterMotor Motor;
        public CharacterDeathCamera DeathCamera;
        [Header("Stable Movement")] public float MaxStableMoveSpeed = 10f;
        public float StableMovementSharpness = 15f;
        public float OrientationSharpness = 10f;
        public OrientationMethod OrientationMethod = OrientationMethod.TowardsCamera;

        [Header("Air Movement")] public float MaxAirMoveSpeed = 15f;
        public float AirAccelerationSpeed = 15f;
        public float Drag = 0.1f;

        [Header("Jumping")] public bool AllowJumpingWhenSliding = false;
        public float JumpUpSpeed = 10f;
        public float JumpScalableForwardSpeed = 10f;
        public float JumpPreGroundingGraceTime = 0f;
        public float JumpPostGroundingGraceTime = 0f;
        [Header("Ladder Climbing")] public float ClimbingSpeed = 4f;
        public float AnchoringDuration = 0.25f;
        public LayerMask InteractionLayer;

        [Header("Misc")] public List<Collider> IgnoredColliders = new List<Collider>();
        public BonusOrientationMethod BonusOrientationMethod = BonusOrientationMethod.None;
        public float BonusOrientationSharpness = 10f;
        public Vector3 Gravity = new Vector3(0, -30f, 0);
        public Transform MeshRoot;
        public Transform CameraFollowPoint;
        public float CrouchedCapsuleHeight = 1f;

        [Header("Jetpack")]
        public float JetpackMaxFuel = 10f;            // tổng số giây dùng được
        public float JetpackFuelConsumeRate = 1f;    // tiêu bao nhiêu giây/giây (thường = 1)
        public float JetpackMaxVerticalSpeed = 3f;  // tốc độ bay lên tối đa
        public float JetpackAcceleration = 3f;       // tăng tốc lên khi giữ nút
        public float JetpackDeceleration = 5f;      // giảm tốc khi thả nút
        public float _jetHorizontalAcceleration = 1.3f;
        
        private float _currentJetpackFuel = 0f;      // bắt đầu = 0, chỉ có khi xem ads
        private bool _jetpackHeld = false;
        private bool _jetpackAvailable = false;      // chỉ true sau khi xem ads
        private float _jetpackVerticalVelocity = 0f; // tốc độ bay lên hiện tại (riêng trục Y)

        [Header("Gravity Buff")]
        public float GravityBuffMultiplier = 0.6f;

        private bool _gravityBuffActive = false;
        private Vector3 _originalGravity;
        private Coroutine _gravityCoroutine;
        
        public event Action OnJetpackExpired;

        public CharacterState CurrentCharacterState { get; private set; }

        private Collider[] _probedColliders = new Collider[8];
        private RaycastHit[] _probedHits = new RaycastHit[8];
        private Vector3 _moveInputVector;
        private Vector3 _lookInputVector;
        private bool _jumpRequested = false;
        private bool _jumpConsumed = false;
        private bool _jumpedThisFrame = false;
        private float _timeSinceJumpRequested = Mathf.Infinity;
        private float _timeSinceLastAbleToJump = 0f;
        private Vector3 _internalVelocityAdd = Vector3.zero;
        private bool _shouldBeCrouching = false;
        private bool _isCrouching = false;

        private Vector3 lastInnerNormal = Vector3.zero;
        private Vector3 lastOuterNormal = Vector3.zero;
        private NHTCharacterAnimationManager characterAnimationManager;
        private NHTCharacterAudioManager audioManager;
        private Rigidbody _rigidbody;
        private float _ladderUpDownInput;
        private NHTLadder _activeLadder { get; set; }

        private ClimbingState _internalClimbingState;

        //Field Cached Highest Position
        private Vector3 _lastStableHighestPosition;
        private float _maxFallDistance = 20f;

        private ClimbingState _climbingState
        {
            get { return _internalClimbingState; }
            set
            {
                _internalClimbingState = value;
                _anchoringTimer = 0f;
                _anchoringStartPosition = Motor.TransientPosition;
                _anchoringStartRotation = Motor.TransientRotation;
            }
        }

        private Vector3 _ladderTargetPosition;
        private Quaternion _ladderTargetRotation;
        private float _onLadderSegmentState = 0;
        private float _anchoringTimer = 0f;
        private Vector3 _anchoringStartPosition = Vector3.zero;
        private Quaternion _anchoringStartRotation = Quaternion.identity;
        private Quaternion _rotationBeforeClimbing = Quaternion.identity;
        public NHTPlayer nHTPlayer;

        public bool IsInvincible { get; set; }

        private void Awake()
        {
            // Handle initial state
            TransitionToState(CharacterState.Default);

            // Assign the characterController to the motor
            Motor.CharacterController = this;
            characterAnimationManager = GetComponent<NHTCharacterAnimationManager>();
            characterAnimationManager?.Initialize();
            audioManager = GetComponent<NHTCharacterAudioManager>();
            audioManager?.Initialize();
            _rigidbody = GetComponent<Rigidbody>();
            
            _originalGravity = Gravity;
        }

        /// <summary>
        /// Handles movement state transitions and enter/exit callbacks
        /// </summary>
        public void TransitionToState(CharacterState newState)
        {
            CharacterState tmpInitialState = CurrentCharacterState;
            OnStateExit(tmpInitialState, newState);
            CurrentCharacterState = newState;
            OnStateEnter(newState, tmpInitialState);
        }

        /// <summary>
        /// Event when entering a state
        /// </summary>
        public void OnStateEnter(CharacterState state, CharacterState fromState)
        {
            switch (state)
            {
                case CharacterState.Default:
                    {
                        break;
                    }
                case CharacterState.Knockback:
                    {
                        nHTPlayer.SetupCameraCinemachine(true);
                        recoveryTimer = RECOVERY_TIME;

                        Motor.enabled = false;
                        // Motor.Capsule.enabled = false;
                        _rigidbody.useGravity = true;
                        if (characterAnimationManager != null)
                        {
                            characterAnimationManager.SetAllRigidbodiesKinematic(false);
                            characterAnimationManager.PlayFalling(true);
                        }

                        AudioManager.Ins.PlaySFX("Uhm");
                        MMVibrationManager.Vibrate();
                        break;
                    }
                case CharacterState.Climbing:
                    {
                        if (characterAnimationManager != null)
                        {
                            characterAnimationManager.ChangeLadderState(true);
                        }

                        _rotationBeforeClimbing = Motor.TransientRotation;

                        Motor.SetMovementCollisionsSolvingActivation(false);
                        Motor.SetGroundSolvingActivation(false);
                        _climbingState = ClimbingState.Anchoring;

                        // Store the target position and rotation to snap to
                        var currentPos =
                            _activeLadder.ClosestPointOnLadderSegment(Motor.TransientPosition, out _onLadderSegmentState);
                        Vector3 ladderForward = _activeLadder.transform.forward;
                        bool isAlongZ = Mathf.Abs(ladderForward.z) > Mathf.Abs(ladderForward.x);

                        if (isAlongZ)
                        {
                            _ladderTargetPosition = new Vector3(transform.position.x, currentPos.y, currentPos.z);
                        }
                        else
                        {
                            _ladderTargetPosition = new Vector3(currentPos.x, currentPos.y, transform.position.z);
                        }

                        _ladderTargetRotation = _activeLadder.transform.rotation;

                        break;
                    }
            }
        }

        /// <summary>
        /// Event when exiting a state
        /// </summary>
        public void OnStateExit(CharacterState state, CharacterState toState)
        {
            switch (state)
            {
                case CharacterState.Default:
                    {
                        break;
                    }
                case CharacterState.Knockback:
                    {
                        nHTPlayer.SetupCameraCinemachine(false);
                        if (characterAnimationManager != null)
                        {
                            characterAnimationManager.ResetAllVelocities();
                            characterAnimationManager.SetAllRigidbodiesKinematic(true);
                            characterAnimationManager.PlayFalling(false);
                        }

                        // 
                        //Motor.SetPositionAndRotation(transform.position, transform.rotation);
                        if (startPos == Vector3.zero) startPos = transform.position;
                        Motor.SetPositionAndRotation(startPos, startRot);
                        // Motor.Capsule.enabled = true;
                        _rigidbody.useGravity = false;
                        Motor.enabled = true;
                        break;
                    }
                case CharacterState.Climbing:
                    {
                        Motor.SetMovementCollisionsSolvingActivation(true);
                        Motor.SetGroundSolvingActivation(true);
                        characterAnimationManager.ChangeLadderState(false);
                        characterAnimationManager.UpdateLadderSpeed(1);
                        break;
                    }
            }
        }

        /// <summary>
        /// This is called every frame by ExamplePlayer in order to tell the character what its inputs are
        /// </summary>
        public void SetInputs(ref PlayerCharacterInputs inputs)
        {
            // Handle ladder transitions
            _ladderUpDownInput = inputs.MoveAxisForward;

            // Clamp input
            Vector3 moveInputVector =
                Vector3.ClampMagnitude(new Vector3(inputs.MoveAxisRight, 0f, inputs.MoveAxisForward), 1f);

            // Calculate camera direction and rotation on the character plane
            Vector3 cameraPlanarDirection =
                Vector3.ProjectOnPlane(inputs.CameraRotation * Vector3.forward, Motor.CharacterUp).normalized;
            if (cameraPlanarDirection.sqrMagnitude == 0f)
            {
                cameraPlanarDirection = Vector3.ProjectOnPlane(inputs.CameraRotation * Vector3.up, Motor.CharacterUp)
                    .normalized;
            }

            Quaternion cameraPlanarRotation = Quaternion.LookRotation(cameraPlanarDirection, Motor.CharacterUp);

            switch (CurrentCharacterState)
            {
                case CharacterState.Default:
                    {
                        // Move and look inputs
                        _moveInputVector = cameraPlanarRotation * moveInputVector;

                        switch (OrientationMethod)
                        {
                            case OrientationMethod.TowardsCamera:
                                _lookInputVector = cameraPlanarDirection;
                                break;
                            case OrientationMethod.TowardsMovement:
                                _lookInputVector = _moveInputVector.normalized;
                                break;
                        }

                        // Jumping input
                        if (inputs.JumpDown && Motor.GroundingStatus.IsStableOnGround)
                        {
                            _timeSinceJumpRequested = 0f;
                            _jumpRequested = true;
                        }

                        // Crouching input
                        if (inputs.CrouchDown)
                        {
                            _shouldBeCrouching = true;

                            if (!_isCrouching)
                            {
                                _isCrouching = true;
                                Motor.SetCapsuleDimensions(0.5f, CrouchedCapsuleHeight, CrouchedCapsuleHeight * 0.5f);
                                MeshRoot.localScale = new Vector3(1f, 0.5f, 1f);
                            }
                        }
                        else if (inputs.CrouchUp)
                        {
                            _shouldBeCrouching = false;
                        }

                        // Jetpack input
                        _jetpackHeld = inputs.JetpackHeld
                                       && _jetpackAvailable
                                       && _currentJetpackFuel > 0f;

                        if (_jetpackHeld && Motor.GroundingStatus.IsStableOnGround)
                        {
                            Motor.ForceUnground();
                        }

                        break;
                    }
                case CharacterState.Climbing:
                    {
                        if (characterAnimationManager != null)
                        {
                            characterAnimationManager.UpdateLadderSpeed(_ladderUpDownInput);
                        }

                        break;
                    }
            }
        }

        /// <summary>
        /// This is called every frame by the AI script in order to tell the character what its inputs are
        /// </summary>
        public void SetInputs(ref AICharacterInputs inputs)
        {
            _moveInputVector = inputs.MoveVector;
            _lookInputVector = inputs.LookVector;
            if (CurrentCharacterState == CharacterState.Climbing)
            {
                _ladderUpDownInput = inputs.MoveVector.z;
            }
        }

        private Quaternion _tmpTransientRot;

        /// <summary>
        /// (Called by KinematicCharacterMotor during its update cycle)
        /// This is called before the character begins its movement update
        /// </summary>
        public void BeforeCharacterUpdate(float deltaTime)
        {
        }

        /// <summary>
        /// (Called by KinematicCharacterMotor during its update cycle)
        /// This is where you tell your character what its rotation should be right now. 
        /// This is the ONLY place where you should set the character's rotation
        /// </summary>
        public void UpdateRotation(ref Quaternion currentRotation, float deltaTime)
        {
            switch (CurrentCharacterState)
            {
                case CharacterState.Default:
                    {
                        if (_lookInputVector.sqrMagnitude > 0f && OrientationSharpness > 0f)
                        {
                            // Smoothly interpolate from current to target look direction
                            Vector3 smoothedLookInputDirection = Vector3.Slerp(Motor.CharacterForward, _lookInputVector,
                                1 - Mathf.Exp(-OrientationSharpness * deltaTime)).normalized;

                            // Set the current rotation (which will be used by the KinematicCharacterMotor)
                            currentRotation = Quaternion.LookRotation(smoothedLookInputDirection, Motor.CharacterUp);
                        }

                        Vector3 currentUp = (currentRotation * Vector3.up);
                        if (BonusOrientationMethod == BonusOrientationMethod.TowardsGravity)
                        {
                            // Rotate from current up to invert gravity
                            Vector3 smoothedGravityDir = Vector3.Slerp(currentUp, -Gravity.normalized,
                                1 - Mathf.Exp(-BonusOrientationSharpness * deltaTime));
                            currentRotation = Quaternion.FromToRotation(currentUp, smoothedGravityDir) * currentRotation;
                        }
                        else if (BonusOrientationMethod == BonusOrientationMethod.TowardsGroundSlopeAndGravity)
                        {
                            if (Motor.GroundingStatus.IsStableOnGround)
                            {
                                Vector3 initialCharacterBottomHemiCenter =
                                    Motor.TransientPosition + (currentUp * Motor.Capsule.radius);

                                Vector3 smoothedGroundNormal = Vector3.Slerp(Motor.CharacterUp,
                                    Motor.GroundingStatus.GroundNormal,
                                    1 - Mathf.Exp(-BonusOrientationSharpness * deltaTime));
                                currentRotation = Quaternion.FromToRotation(currentUp, smoothedGroundNormal) *
                                                  currentRotation;

                                // Move the position to create a rotation around the bottom hemi center instead of around the pivot
                                Motor.SetTransientPosition(initialCharacterBottomHemiCenter +
                                                           (currentRotation * Vector3.down * Motor.Capsule.radius));
                            }
                            else
                            {
                                Vector3 smoothedGravityDir = Vector3.Slerp(currentUp, -Gravity.normalized,
                                    1 - Mathf.Exp(-BonusOrientationSharpness * deltaTime));
                                currentRotation = Quaternion.FromToRotation(currentUp, smoothedGravityDir) *
                                                  currentRotation;
                            }
                        }
                        else
                        {
                            Vector3 smoothedGravityDir = Vector3.Slerp(currentUp, Vector3.up,
                                1 - Mathf.Exp(-BonusOrientationSharpness * deltaTime));
                            currentRotation = Quaternion.FromToRotation(currentUp, smoothedGravityDir) * currentRotation;
                        }

                        break;
                    }
                case CharacterState.Climbing:
                    {
                        switch (_climbingState)
                        {
                            case ClimbingState.Climbing:
                                currentRotation = _activeLadder.transform.rotation;
                                break;
                            case ClimbingState.Anchoring:
                            case ClimbingState.DeAnchoring:
                                currentRotation = Quaternion.Slerp(_anchoringStartRotation, _ladderTargetRotation,
                                    (_anchoringTimer / AnchoringDuration));
                                break;
                        }

                        break;
                    }
            }
        }

        /// <summary>
        /// (Called by KinematicCharacterMotor during its update cycle)
        /// This is where you tell your character what its velocity should be right now. 
        /// This is the ONLY place where you can set the character's velocity
        /// </summary>
        public void UpdateVelocity(ref Vector3 currentVelocity, float deltaTime)
        {
            switch (CurrentCharacterState)
            {
                case CharacterState.Default:
                    {
                        // Ground movement
                        if (Motor.GroundingStatus.IsStableOnGround)
                        {
                            float currentVelocityMagnitude = currentVelocity.magnitude;

                            Vector3 effectiveGroundNormal = Motor.GroundingStatus.GroundNormal;

                            // Reorient velocity on slope
                            currentVelocity = Motor.GetDirectionTangentToSurface(currentVelocity, effectiveGroundNormal) *
                                              currentVelocityMagnitude;

                            // Calculate target velocity
                            Vector3 inputRight = Vector3.Cross(_moveInputVector, Motor.CharacterUp);
                            Vector3 reorientedInput = Vector3.Cross(effectiveGroundNormal, inputRight).normalized *
                                                      _moveInputVector.magnitude;
                            Vector3 targetMovementVelocity = reorientedInput * MaxStableMoveSpeed;

                            // Smooth movement Velocity
                            currentVelocity = Vector3.Lerp(currentVelocity, targetMovementVelocity,
                                1f - Mathf.Exp(-StableMovementSharpness * deltaTime));
                            characterAnimationManager.UpdateAnimation(currentVelocity,
                                Motor.GroundingStatus.IsStableOnGround);
                            audioManager.UpdateAudio(currentVelocity, Motor.GroundingStatus.IsStableOnGround);

                            // reset jetpack
                            if (!_jetpackHeld)
                            {
                                _jetpackVerticalVelocity = 0f;
                            }
                        }
                        // Air movement
                        else
                        {
                            // Add move input
                            if (_moveInputVector.sqrMagnitude > 0f)
                            {
                                Vector3 addedVelocity = _moveInputVector * AirAccelerationSpeed * deltaTime;

                                Vector3 currentVelocityOnInputsPlane =
                                    Vector3.ProjectOnPlane(currentVelocity, Motor.CharacterUp);

                                // Limit air velocity from inputs
                                if (currentVelocityOnInputsPlane.magnitude < MaxAirMoveSpeed)
                                {
                                    // clamp addedVel to make total vel not exceed max vel on inputs plane
                                    Vector3 newTotal = Vector3.ClampMagnitude(currentVelocityOnInputsPlane + addedVelocity,
                                        MaxAirMoveSpeed);
                                    addedVelocity = newTotal - currentVelocityOnInputsPlane;
                                }
                                else
                                {
                                    // Make sure added vel doesn't go in the direction of the already-exceeding velocity
                                    if (Vector3.Dot(currentVelocityOnInputsPlane, addedVelocity) > 0f)
                                    {
                                        addedVelocity = Vector3.ProjectOnPlane(addedVelocity,
                                            currentVelocityOnInputsPlane.normalized);
                                    }
                                }

                                // Prevent air-climbing sloped walls
                                if (Motor.GroundingStatus.FoundAnyGround)
                                {
                                    if (Vector3.Dot(currentVelocity + addedVelocity, addedVelocity) > 0f)
                                    {
                                        Vector3 perpenticularObstructionNormal = Vector3
                                            .Cross(Vector3.Cross(Motor.CharacterUp, Motor.GroundingStatus.GroundNormal),
                                                Motor.CharacterUp).normalized;
                                        addedVelocity =
                                            Vector3.ProjectOnPlane(addedVelocity, perpenticularObstructionNormal);
                                    }
                                }

                                characterAnimationManager.UpdateAnimation(currentVelocity,
                                    false);
                                // Apply added velocity
                                currentVelocity += addedVelocity;
                                audioManager.UpdateAudio(Vector3.zero, false);
                            }
                            else
                            {
                                // Không có input → giảm tốc ngang dần về 0
                                Vector3 horizontalVel = Vector3.ProjectOnPlane(currentVelocity, Motor.CharacterUp);
                                Vector3 verticalVel = Vector3.Project(currentVelocity, Motor.CharacterUp);

                                // Lerp phần ngang về 0, giữ nguyên phần dọc
                                horizontalVel = Vector3.Lerp(horizontalVel, Vector3.zero, 5f * deltaTime);
                                currentVelocity = horizontalVel + verticalVel;
                            }

                            // Gravity
                            currentVelocity += Gravity * deltaTime;

                            // Drag
                            currentVelocity *= (1f / (1f + (Drag * deltaTime)));
                        }

                        // jetpack
                        if (_jetpackHeld)
                        {
                            // Tăng dần vận tốc lên
                            _jetpackVerticalVelocity = Mathf.MoveTowards(
                                _jetpackVerticalVelocity,
                                JetpackMaxVerticalSpeed,
                                JetpackAcceleration * deltaTime
                            );
                        }
                        else
                        {
                            // Giảm dần về 0 khi thả
                            _jetpackVerticalVelocity = Mathf.MoveTowards(
                                _jetpackVerticalVelocity,
                                0f,
                                JetpackDeceleration * deltaTime
                            );
                        }

                        // Cộng vận tốc jetpack vào trục Y (override phần Y từ gravity)
                        // Tách phần ngang ra, thay phần Y bằng jetpack
                        if (_jetpackVerticalVelocity > 0f)
                        {
                            Vector3 horizontalVel = Vector3.ProjectOnPlane(currentVelocity, Motor.CharacterUp);
                            float currentVertical = Vector3.Dot(currentVelocity, Motor.CharacterUp);

                            // Jetpack override phần vertical nếu jetpackVel lớn hơn
                            float finalVertical = Mathf.Max(currentVertical, _jetpackVerticalVelocity);
                            horizontalVel = new Vector3( horizontalVel.x * _jetHorizontalAcceleration, horizontalVel.y, horizontalVel.z * _jetHorizontalAcceleration);
                            currentVelocity = horizontalVel + Motor.CharacterUp * finalVertical ;
                        }

                        // Handle jumping
                        _jumpedThisFrame = false;
                        _timeSinceJumpRequested += deltaTime;
                        if (_jumpRequested)
                        {
                            // See if we actually are allowed to jump
                            if (!_jumpConsumed &&
                                ((AllowJumpingWhenSliding
                                     ? Motor.GroundingStatus.FoundAnyGround
                                     : Motor.GroundingStatus.IsStableOnGround) ||
                                 _timeSinceLastAbleToJump <= JumpPostGroundingGraceTime))
                            {
                                // Calculate jump direction before ungrounding
                                Vector3 jumpDirection = Motor.CharacterUp;
                                if (Motor.GroundingStatus.FoundAnyGround && !Motor.GroundingStatus.IsStableOnGround)
                                {
                                    jumpDirection = Motor.GroundingStatus.GroundNormal;
                                }

                                // Makes the character skip ground probing/snapping on its next update. 
                                // If this line weren't here, the character would remain snapped to the ground when trying to jump. Try commenting this line out and see.
                                Motor.ForceUnground();

                                // Add to the return velocity and reset jump state
                                currentVelocity += (jumpDirection * JumpUpSpeed) -
                                                   Vector3.Project(currentVelocity, Motor.CharacterUp);
                                currentVelocity += (_moveInputVector * JumpScalableForwardSpeed);
                                _jumpRequested = false;
                                _jumpConsumed = true;
                                _jumpedThisFrame = true;
                                // characterAnimationManager.OnJump();
                                audioManager.PlayJumpSound();
                            }
                        }

                        // Take into account additive velocity
                        if (_internalVelocityAdd.sqrMagnitude > 0f)
                        {
                            currentVelocity += _internalVelocityAdd;
                            _internalVelocityAdd = Vector3.zero;
                        }

                        break;
                    }
                case CharacterState.Climbing:
                    {
                        currentVelocity = Vector3.zero;

                        switch (_climbingState)
                        {
                            case ClimbingState.Climbing:
                                currentVelocity = (_ladderUpDownInput * _activeLadder.transform.up).normalized *
                                                  ClimbingSpeed;
                                break;
                            case ClimbingState.Anchoring:
                            case ClimbingState.DeAnchoring:
                                Vector3 tmpPosition = Vector3.Lerp(_anchoringStartPosition, _ladderTargetPosition,
                                    (_anchoringTimer / AnchoringDuration));
                                currentVelocity =
                                    Motor.GetVelocityForMovePosition(Motor.TransientPosition, tmpPosition, deltaTime);
                                break;
                        }

                        audioManager.UpdateAudio(Vector3.zero, false);
                        characterAnimationManager.UpdateAnimation(currentVelocity,
                            false);
                        break;
                    }
            }
        }

        /// <summary>
        /// (Called by KinematicCharacterMotor during its update cycle)
        /// This is called after the character has finished its movement update
        /// </summary>
        public void AfterCharacterUpdate(float deltaTime)
        {
            switch (CurrentCharacterState)
            {
                case CharacterState.Default:
                    {
                        // Handle jump-related values
                        {
                            // Handle jumping pre-ground grace period
                            if (_jumpRequested && _timeSinceJumpRequested > JumpPreGroundingGraceTime)
                            {
                                _jumpRequested = false;
                            }

                            if (AllowJumpingWhenSliding
                                    ? Motor.GroundingStatus.FoundAnyGround
                                    : Motor.GroundingStatus.IsStableOnGround)
                            {
                                // If we're on a ground surface, reset jumping values
                                if (!_jumpedThisFrame)
                                {
                                    _jumpConsumed = false;
                                }

                                _timeSinceLastAbleToJump = 0f;
                            }
                            else
                            {
                                // Keep track of time since we were last able to jump (for grace period)
                                _timeSinceLastAbleToJump += deltaTime;
                            }
                        }

                        // Handle uncrouching
                        if (_isCrouching && !_shouldBeCrouching)
                        {
                            // Do an overlap test with the character's standing height to see if there are any obstructions
                            Motor.SetCapsuleDimensions(0.5f, 2f, 1f);
                            if (Motor.CharacterOverlap(
                                    Motor.TransientPosition,
                                    Motor.TransientRotation,
                                    _probedColliders,
                                    Motor.CollidableLayers,
                                    QueryTriggerInteraction.Ignore) > 0)
                            {
                                // If obstructions, just stick to crouching dimensions
                                Motor.SetCapsuleDimensions(0.5f, CrouchedCapsuleHeight, CrouchedCapsuleHeight * 0.5f);
                            }
                            else
                            {
                                // If no obstructions, uncrouch
                                MeshRoot.localScale = new Vector3(1f, 1f, 1f);
                                _isCrouching = false;
                            }
                        }

                        if (_jetpackHeld)
                        {
                            _currentJetpackFuel -= JetpackFuelConsumeRate * deltaTime;
                            _currentJetpackFuel = Mathf.Max(0f, _currentJetpackFuel);

                            if (_currentJetpackFuel <= 0f)
                            {
                                _jetpackVerticalVelocity = 0f;
                                _jetpackAvailable = false;
                                _jetpackHeld = false;
                                characterAnimationManager.ShowJetPack(false);
                                OnJetpackExpired?.Invoke();
                            }
                        }

                        break;
                    }
                case CharacterState.Climbing:
                    {
                        switch (_climbingState)
                        {
                            case ClimbingState.Climbing:
                                // Detect getting off ladder during climbing
                                _activeLadder.ClosestPointOnLadderSegment(Motor.TransientPosition,
                                    out _onLadderSegmentState);
                                if (Mathf.Abs(_onLadderSegmentState) > 0.05f)
                                {
                                    _climbingState = ClimbingState.DeAnchoring;

                                    // If we're higher than the ladder top point
                                    if (_onLadderSegmentState > 0)
                                    {
                                        Vector3 ladderForward = _activeLadder.transform.forward;
                                        bool isAlongZ = Mathf.Abs(ladderForward.z) > Mathf.Abs(ladderForward.x);

                                        if (isAlongZ)
                                        {
                                            _ladderTargetPosition = new Vector3(transform.position.x,
                                                _activeLadder.TopReleasePoint.position.y,
                                                _activeLadder.TopReleasePoint.position.z);
                                        }
                                        else
                                        {
                                            _ladderTargetPosition = new Vector3(_activeLadder.TopReleasePoint.position.x,
                                                _activeLadder.TopReleasePoint.position.y, transform.position.z);
                                        }

                                        _ladderTargetRotation = _activeLadder.TopReleasePoint.rotation;
                                    }
                                    // If we're lower than the ladder bottom point
                                    else if (_onLadderSegmentState < 0)
                                    {
                                        Vector3 ladderForward = _activeLadder.transform.forward;
                                        bool isAlongZ = Mathf.Abs(ladderForward.z) > Mathf.Abs(ladderForward.x);

                                        if (isAlongZ)
                                        {
                                            _ladderTargetPosition = new Vector3(transform.position.x,
                                                _activeLadder.BottomReleasePoint.position.y,
                                                _activeLadder.BottomReleasePoint.position.z);
                                        }
                                        else
                                        {
                                            _ladderTargetPosition = new Vector3(_activeLadder.BottomReleasePoint.position.x,
                                                _activeLadder.BottomReleasePoint.position.y, transform.position.z);
                                        }

                                        _ladderTargetRotation = _activeLadder.BottomReleasePoint.rotation;
                                    }
                                }

                                break;
                            case ClimbingState.Anchoring:
                            case ClimbingState.DeAnchoring:
                                // Detect transitioning out from anchoring states
                                if (_anchoringTimer >= AnchoringDuration)
                                {
                                    if (_climbingState == ClimbingState.Anchoring)
                                    {
                                        _climbingState = ClimbingState.Climbing;
                                    }
                                    else if (_climbingState == ClimbingState.DeAnchoring)
                                    {
                                        TransitionToState(CharacterState.Default);
                                    }
                                }

                                // Keep track of time since we started anchoring
                                _anchoringTimer += deltaTime;
                                break;
                        }

                        break;
                    }
            }
        }

        // private void Update()
        // {
        //     if(CurrentCharacterState == CharacterState.Knockback)
        //     {
        //         recoveryTimer -= Time.deltaTime;
        //         audioManager.StopFootstepSound();
        //         if (recoveryTimer <= 0f)
        //         {
        //             if (characterAnimationManager!= null && characterAnimationManager.IsRagdollStopped())
        //             {
        //                 TransitionToState(CharacterState.Default);
        //             }
        //         }
        //     }
        // }

        public void PostGroundingUpdate(float deltaTime)
        {
            // Handle landing and leaving ground
            if (Motor.GroundingStatus.IsStableOnGround && !Motor.LastGroundingStatus.IsStableOnGround)
            {
                OnLanded();
            }
            else if (!Motor.GroundingStatus.IsStableOnGround && Motor.LastGroundingStatus.IsStableOnGround)
            {
                OnLeaveStableGround();
            }

            if (Motor.GroundingStatus.IsStableOnGround)
            {
                float currentY = Motor.TransientPosition.y;

                if (currentY >= _lastStableHighestPosition.y - 0.5f)
                {
                    _lastStableHighestPosition = Motor.TransientPosition;
                }
            }
        }

        public bool IsColliderValidForCollisions(Collider coll)
        {
            if (IgnoredColliders.Count == 0)
            {
                return true;
            }

            if (IgnoredColliders.Contains(coll))
            {
                return false;
            }

            return true;
        }

        public void OnGroundHit(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint,
            ref HitStabilityReport hitStabilityReport)
        {
        }


        public void OnMovementHit(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint,
            ref HitStabilityReport hitStabilityReport)
        {
            // switch (CurrentCharacterState)
            // {
            //     case CharacterState.Default:
            //     {
            //         if (Motor.GroundingStatus.IsStableOnGround && 
            //             !hitStabilityReport.IsStable &&
            //             _moveInputVector.magnitude > 0.1f &&
            //             Vector3.Dot(_moveInputVector.normalized, -hitNormal) > 0.5f && hitStabilityReport.LedgeDetected && !hitCollider.CompareTag("Ladder"))
            //         { 
            //             _timeSinceJumpRequested = 0f;
            //             _jumpRequested = true;
            //             Debug.Log("Auto jump activated!");
            //         }
            //         break;
            //     }
            // }
        }

        public void AddVelocity(Vector3 velocity)
        {
            switch (CurrentCharacterState)
            {
                case CharacterState.Default:
                    {
                        _internalVelocityAdd += velocity;
                        break;
                    }
            }
        }

        public void ProcessHitStabilityReport(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint,
            Vector3 atCharacterPosition, Quaternion atCharacterRotation, ref HitStabilityReport hitStabilityReport)
        {
            switch (CurrentCharacterState)
            {
                case CharacterState.Default:
                    {
                        if (Motor.GroundingStatus.IsStableOnGround &&
                            !hitStabilityReport.IsStable &&
                            _moveInputVector.magnitude > 0.1f &&
                            Vector3.Dot(_moveInputVector.normalized, -hitNormal) > 0.5f &&
                            hitStabilityReport.LedgeDetected && !hitCollider.CompareTag("Ladder"))
                        {
                            _timeSinceJumpRequested = 0f;
                            _jumpRequested = true;
                            Debug.Log("Auto jump activated!");
                        }

                        break;
                    }
            }
        }

        protected void OnLanded()
        {
            if (!Motor.GroundingStatus.IsStableOnGround) return;
            characterAnimationManager.OnLand();
            audioManager.PlayLandSound();
            float fallDistance = _lastStableHighestPosition.y - Motor.TransientPosition.y;
            if (fallDistance > _maxFallDistance)
            {
                // if (!DeathCamera.isPlaying)
                // {
                if (!UIManager.Ins.IsOpened<UIRevive>())
                {
                    // DOVirtual.DelayedCall(0.5f, () =>
                    // {
                    UIManager.Ins.OpenUI<UIRevive>();
                    // });
                }
                // DeathCamera.OnCharacterDeath();
                // }
            }
        }

        protected void OnLeaveStableGround()
        {
            if (IsKnockedOut()) return;
            characterAnimationManager.OnJump();
        }

        public void OnDiscreteCollisionDetected(Collider hitCollider)
        {
        }

        private bool _isNearLadder = false;
        private NHTLadder _nearbyLadder = null;

        public void SetActiveLadder(NHTLadder ladder, bool isNear)
        {
            if (IsKnockedOut()) return;
            _nearbyLadder = isNear ? ladder : null;
            _isNearLadder = isNear;

            if (isNear && CurrentCharacterState == CharacterState.Default)
            {
                _activeLadder = ladder;
                TransitionToState(CharacterState.Climbing);
            }
            else if (!isNear && CurrentCharacterState == CharacterState.Climbing && _activeLadder == ladder)
            {
                _climbingState = ClimbingState.DeAnchoring;
                _ladderTargetPosition = Motor.TransientPosition;
                _ladderTargetRotation = _rotationBeforeClimbing;
            }
        }

        public bool IsOnLadder(NHTLadder ladder) => _activeLadder == ladder;

        private const float fallingDelay = 1.5f;
        private float fallingTimer = 0f;

        private const float checkGroundDelay = 0.2f;
        private float checkGroundTimer = 0f;
        private bool isGroundedCached;

        // find update
        private void Update()
        {
            if (CurrentCharacterState == CharacterState.Knockback)
            {
                recoveryTimer -= Time.deltaTime;
                fallingTimer += Time.deltaTime;
                checkGroundTimer += Time.deltaTime;

                audioManager.StopFootstepSound();

                if (recoveryTimer <= 0f)
                {
                    if (checkGroundTimer >= checkGroundDelay)
                    {
                        checkGroundTimer = 0f;
                        isGroundedCached = IsGrounded();
                    }

                    if (fallingTimer >= fallingDelay && !isGroundedCached)
                    {
                        fallingTimer = 0f;
                        checkGroundTimer = 0f;

                        if (!UIManager.Ins.IsOpened<UIRevive>())
                        {
                            // DOVirtual.DelayedCall(0.5f, () =>
                            // {
                            UIManager.Ins.OpenUI<UIRevive>();
                            // });
                        }
                    }
                    else if (characterAnimationManager != null &&
                        (characterAnimationManager.IsRagdollStopped() || fallingTimer >= fallingDelay))
                    {
                        TransitionToState(CharacterState.Default);
                        fallingTimer = 0f;
                        checkGroundTimer = 0f;

                        BuffInvincible();
                    }
                }
            }
        }

        private bool IsGrounded()
        {
            return Physics.SphereCast(transform.position, 0.2f, Vector3.down, out RaycastHit hit, 0.7f, layerMask: 1 << 0, QueryTriggerInteraction.Ignore);
        }

        private float recoveryTimer;
        private const float RECOVERY_TIME = 3.5f;
        public bool canAttack = true;
        private Vector3 startPos;
        private Quaternion startRot;

        public bool CanAttack
        {
            get => canAttack;
            set => canAttack = value;
        }

        // public string CharacterName => DataManager.Ins.LoadPlayerName();
        [Button]
        public void TakeDamage(Vector3 attackerPosition, float forceAmount = 500f)
        {
            if (IsInvincible || CurrentCharacterState == CharacterState.Knockback) return;

            TransitionToState(CharacterState.Knockback);

            startPos = transform.position;
            startRot = transform.rotation;

            if (characterAnimationManager != null)
            {
                characterAnimationManager.ApplyKnockbackForce(attackerPosition, forceAmount);
            }

            AudioManager.Ins.PlaySFX("PlayerPain");
        }

        public Transform GetTransform()
        {
            return transform;
        }

        public void SetCharacterPosition(Vector3 position, bool instant)
        {
            //Debug.Log(gameObject.name + " "+ "Check" + position + " " + instant);
            if (instant)
            {
                // if (IsKnockedOut())
                // {
                //     transform.position = position;
                //     return;
                // }
                TransitionToState(CharacterState.Default);
                Motor.SetPosition(position);
            }
            else
            {
                // Vector3 delta = newPosition - transform.position;
                // Motor.set
            }
        }

        public bool IsKnocked => IsKnockedOut();

        public bool IsKnockedOut()
        {
            return CurrentCharacterState == CharacterState.Knockback;
        }

        public Vector3 GetLastStableHighestPosition() => _lastStableHighestPosition;

        [Button]
        public void ReviveAtHighestPosition(bool isReset)
        {
            Debug.Log("ReviveAtHighestPosition" + isReset);
            if (isReset)
            {
                BuffInvincible();
                SetCharacterPosition(_lastStableHighestPosition, true);
            }
            else
            {
                _lastStableHighestPosition = Motor.TransientPosition;
            }
        }

        public void ResetLastStableHighestPosition()
        {
            _lastStableHighestPosition = Motor.TransientPosition;
        }


        // Invincible: new code
        private float invincibleEndTime;
        private Coroutine invincibleCoroutine;

        public void BuffInvincible(float duration = 2f)
        {
            float newEndTime = Time.time + duration;

            if (IsInvincible)
            {
                float remainingTime = invincibleEndTime - Time.time;

                if (remainingTime >= duration)
                    return;
            }

            invincibleEndTime = newEndTime;

            if (invincibleCoroutine != null)
            {
                StopCoroutine(invincibleCoroutine);
            }

            invincibleCoroutine = StartCoroutine(InvincibleCoroutine());
        }

        private IEnumerator InvincibleCoroutine()
        {
            IsInvincible = true;
            characterAnimationManager?.ShowBuffInvincibleEffect(true);
            audioManager.PlayerInvincibleSound();

            while (Time.time < invincibleEndTime)
            {
                yield return null;
            }

            IsInvincible = false;
            characterAnimationManager?.ShowBuffInvincibleEffect(false);
            invincibleCoroutine = null;
        }

        private Coroutine jetpackCoroutine;

        [Button("Test JetPack")]
        public void GrantJetpack(float duration)
        {
            _jetpackVerticalVelocity = 0f;
            JetpackMaxFuel = duration;
            _currentJetpackFuel = JetpackMaxFuel;
            _jetpackAvailable = true;
            characterAnimationManager.ShowJetPack(true);
            UIManager.Ins.GetUI<UIGamePlay>().JetPackButton.gameObject.SetActive(true);

            if (jetpackCoroutine != null) StopCoroutine(jetpackCoroutine);
            jetpackCoroutine = StartCoroutine(JetPackCoroutine());
        }

        private IEnumerator JetPackCoroutine()
        {
            yield return new WaitForSeconds(JetpackMaxFuel);

            nHTPlayer.HideJetPack();
            _jetpackVerticalVelocity = 0f;
            jetpackCoroutine = null;
            _jetpackAvailable = false;
            characterAnimationManager.ShowJetPack(false);
            UIManager.Ins.GetUI<UIGamePlay>().JetPackButton.gameObject.SetActive(false);
        }

        public float GetJetpackFuelRatio() => _currentJetpackFuel / JetpackMaxFuel;
        public bool IsJetpackAvailable => _jetpackAvailable;
        
        
        [Button("Grant Gravity Buff")]
        public void GrantGravityBuff(float duration = 5f)
        {
            if (_gravityCoroutine != null)
                StopCoroutine(_gravityCoroutine);

            _gravityCoroutine = StartCoroutine(GravityBuffCoroutine(duration));
        }

        private IEnumerator GravityBuffCoroutine(float duration)
        {
            _gravityBuffActive = true;
            Gravity = _originalGravity * GravityBuffMultiplier;

            characterAnimationManager?.ShowGravityBuffEffect(true);

            yield return new WaitForSeconds(duration);

            Gravity = _originalGravity;
            _gravityBuffActive = false;
            _gravityCoroutine = null;

            characterAnimationManager?.ShowGravityBuffEffect(false);
        }

        public bool IsGravityBuffActive => _gravityBuffActive;
        
        
        public void ShowBloodFX()
        {
            characterAnimationManager.ShowBloodFX();
            characterAnimationManager.ShowBloodAreaFX();
        }

        [Button("Check State")]
        private void CheckState()
        {
            Debug.Log(gameObject.name + " is " + CurrentCharacterState);
        }
    }
}