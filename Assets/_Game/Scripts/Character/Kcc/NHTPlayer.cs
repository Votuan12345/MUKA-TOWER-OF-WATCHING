
using System;
using Cinemachine;
using UnityEngine;
using KinematicCharacterController;

namespace NHT
{
    public class NHTPlayer : MonoBehaviour
    {
        public NHTCharacterController Character;
        public NHTCharacterCamera CharacterCamera;
        public CinemachineVirtualCamera Camera;
        public NHTCharacterCameraManager CameraManager;
        private const string MouseScrollInput = "Mouse ScrollWheel";
        private LookPad lookPad;
        private FloatingOnScreenStick joystick;
        private ButtonHandler jumpButton;
        private ButtonHandler jetpackButton;
        private bool isJumping;
        private bool isJetpack;
        private Vector2 currentLookInput = Vector2.zero;
        private float sensitivityMultiplier = 1.2f;
        private Action<object> updateCameraSensitivity;
        private void Start()
        {

            // Tell camera to follow transform
            CharacterCamera.SetFollowTransform(Character.CameraFollowPoint);

            // Ignore the character's collider(s) for camera obstruction checks
            CharacterCamera.IgnoredColliders.Clear();
            CharacterCamera.IgnoredColliders.AddRange(Character.GetComponentsInChildren<Collider>());
            lookPad = UIManager.Ins.GetUI<UIGamePlay>().LookPad;
            joystick = UIManager.Ins.GetUI<UIGamePlay>().JoyStick;
            jumpButton = UIManager.Ins.GetUI<UIGamePlay>().JumpBtn;
            jumpButton.AddPointerDownAction(() =>
            {
                isJumping = true;
            });
            jumpButton.AddPointerUpAction(()=>isJumping = false);

            jetpackButton = UIManager.Ins.GetUI<UIGamePlay>().JetPackButton;
            jetpackButton.AddPointerDownAction(() =>
            {
                isJetpack = true;
            });
            jetpackButton.AddPointerUpAction(() => isJetpack = false);
        }

        private void Update()
        {
            HandleCharacterInput();
        }

        private void LateUpdate()
        {
            if (CharacterCamera.isUsingCinemachine)
                return;
            // Handle rotating the camera along with physics movers
            if (CharacterCamera.RotateWithPhysicsMover && Character.Motor.AttachedRigidbody != null)
            {
                CharacterCamera.PlanarDirection = Character.Motor.AttachedRigidbody.GetComponent<PhysicsMover>().RotationDeltaFromInterpolation * CharacterCamera.PlanarDirection;
                CharacterCamera.PlanarDirection = Vector3.ProjectOnPlane(CharacterCamera.PlanarDirection, Character.Motor.CharacterUp).normalized;
            }

            HandleCameraInput();
        }

        public void HideJetPack()
        {
            isJetpack = false;
        }
        private void HandleCameraInput()
        {
            // Create the look input vector for the camera
            // float mouseLookAxisUp = Input.GetAxisRaw(MouseYInput);
            // float mouseLookAxisRight = Input.GetAxisRaw(MouseXInput);
            float mouseLookAxisUp = GetProcessedLookInput().y;
            float mouseLookAxisRight = GetProcessedLookInput().x;

            Vector3 lookInputVector = new Vector3(mouseLookAxisRight, mouseLookAxisUp, 0f);

            // Input for zooming the camera (disabled in WebGL because it can cause problems)
            float scrollInput = -Input.GetAxis(MouseScrollInput);
#if UNITY_WEBGL
        scrollInput = 0f;
#endif

            // Apply inputs to the camera
            CharacterCamera.UpdateWithInput(Time.deltaTime, scrollInput, lookInputVector);

            // Handle toggling zoom level
            // if (Input.GetMouseButtonDown(1))
            // {
            //     CharacterCamera.TargetDistance = (CharacterCamera.TargetDistance == 0f) ? CharacterCamera.DefaultDistance : 0f;
            // }
        }

        private void HandleCharacterInput()
        {
            PlayerCharacterInputs characterInputs = new PlayerCharacterInputs();

            // Build the CharacterInputs struct
            characterInputs.MoveAxisForward = joystick.Input.y;
            characterInputs.MoveAxisRight = joystick.Input.x;
            #if UNITY_EDITOR
            float h = Input.GetAxisRaw("Horizontal");
            float v = Input.GetAxisRaw("Vertical");
            isJumping = Input.GetKeyDown(KeyCode.Space);

            //characterInputs.JetpackHeld = Input.GetKey(KeyCode.R);
            characterInputs.MoveAxisForward = v;
            characterInputs.MoveAxisRight = h;
            #endif
            characterInputs.CameraRotation = CharacterCamera.Transform.rotation;
            characterInputs.JumpDown = isJumping;
            characterInputs.CrouchDown = Input.GetKeyDown(KeyCode.C);
            characterInputs.CrouchUp = Input.GetKeyUp(KeyCode.C);
            characterInputs.JetpackHeld = isJetpack;

            // Apply inputs to character
            Character.SetInputs(ref characterInputs);
            ParkourGameManager.Ins.CheckPlayerInput(characterInputs.MoveAxisForward > 0.2f 
                                                                    || characterInputs.MoveAxisRight > 0.2f);
        }
        
        private Vector2 GetProcessedLookInput()
        {
            Vector2 targetInput;
        
            if (lookPad.IsPressed || lookPad.LookInput.magnitude >= 0.1f)
            {
                targetInput = lookPad.LookInput * sensitivityMultiplier;
            }
            else
            {
                targetInput = GetJoystickInput();
            }
            // currentLookInput = Vector2.Lerp(currentLookInput, targetInput, Time.deltaTime * 12f);
            currentLookInput = targetInput;
            return currentLookInput;
        }
        private Vector2 GetJoystickInput()
        {
            Vector2 joystickInput = joystick.Input;
            if (Mathf.Abs(joystickInput.x) < 0.3f)
            {
                joystickInput.x = 0f;
            }
            joystickInput.y = 0;
            joystickInput.x /= 2f;
            return joystickInput;
        }
        // protected  void OnEnable()
        // {
        //     updateCameraSensitivity = param =>
        //     {
        //         sensitivityMultiplier = DataManager.Ins.GetSensitivity();
        //     };
        //     EventDispatcher.Ins.RegisterListener(EventID.OnUpdateSetting, updateCameraSensitivity);
        // }
        //
        // protected void OnDisable()
        // {
        //     EventDispatcher.Ins.RemoveListener(EventID.OnUpdateSetting, updateCameraSensitivity);
        // }
        public void SetupCameraCinemachine(bool value)
        {
            CharacterCamera.isUsingCinemachine = value;
            Camera.enabled = (value);
            CameraManager.enabled = value;
        }
    }
}