// using System;
// using Cinemachine;
// using DG.Tweening;
// using NHT;
// using UnityEngine;
//
// public class NHTCharacterCameraManager : MonoBehaviour
// {
//     [Header("Cinemachine")] [Tooltip("The CM virtual Camera following the target.")]
//     public CinemachineVirtualCamera followCamera;
//
//     [Tooltip("The follow target set in the Cinemachine Virtual Camera that the camera will follow.")]
//     public GameObject followTarget;
//
//     [Tooltip("The default distance behind the Follow target.")] [SerializeField]
//     public float followDistance = 5.0f;
//
//     [Tooltip("The minimum distance to Follow target.")] [SerializeField]
//     public float followMinDistance = 2.0f;
//
//     [Tooltip("The maximum distance to Follow target.")] [SerializeField]
//     public float followMaxDistance = 10.0f;
//
//     [Tooltip("How far in degrees can you move the camera up.")]
//     public float maxPitch = 80.0f;
//
//     [Tooltip("How far in degrees can you move the camera down.")]
//     public float minPitch = -80.0f;
//
//     [Space(15.0f)] public bool invertLook = true;
//
//     [Tooltip("Mouse look sensitivity")] public Vector2 lookSensitivity = new Vector2(1.5f, 1.25f);
//
//     private float _cameraTargetYaw;
//     private float _cameraTargetPitch;
//     private Cinemachine3rdPersonFollow _cmThirdPersonFollow;
//     private LookPad _lookPad;
//     private FloatingOnScreenStick joystick;
//     protected float _followDistanceSmoothVelocity;
//     private Vector2 currentLookInput = Vector2.zero;
//     private float sensitivityMultiplier;
//     private Action<object> updateCameraSensitivity;
//     private ButtonHandler jumpButton;
//     private bool isJumping;
//     public NHTCharacterController Character;
//     public Camera camera;
//     public void AddControlYawInput(float value, float minValue = -180.0f, float maxValue = 180.0f)
//     {
//         if (value != 0.0f) _cameraTargetYaw = MathLib.ClampAngle(_cameraTargetYaw + value, minValue, maxValue);
//     }
//     public void AddControlPitchInput(float value, float minValue = -80.0f, float maxValue = 80.0f)
//     {
//         if (value == 0.0f)
//             return;
//
//         if (invertLook)
//             value = -value;
//
//         _cameraTargetPitch = MathLib.ClampAngle(_cameraTargetPitch + value, minValue, maxValue);
//     }
//
//     public virtual void AddControlZoomInput(float value)
//     {
//         followDistance = Mathf.Clamp(followDistance - value, followMinDistance, followMaxDistance);
//     }
//
//     private void UpdateCamera()
//     {
//         followTarget.transform.rotation = Quaternion.Euler(_cameraTargetPitch, _cameraTargetYaw, 0.0f);
//
//         _cmThirdPersonFollow.CameraDistance =
//             Mathf.SmoothDamp(_cmThirdPersonFollow.CameraDistance, followDistance, ref _followDistanceSmoothVelocity,
//                 0.1f);
//     }
//
//     private void Awake()
//     {
//         _cmThirdPersonFollow = followCamera.GetCinemachineComponent<Cinemachine3rdPersonFollow>();
//         if (_cmThirdPersonFollow)
//             _cmThirdPersonFollow.CameraDistance = followDistance;
//         _lookPad = UIManager.Ins.GetUI<UIGamePlay>().LookPad;
//         joystick = UIManager.Ins.GetUI<UIGamePlay>().JoyStick;
//         sensitivityMultiplier = DataManager.Ins.GetSensitivity();
//         jumpButton = UIManager.Ins.GetUI<UIGamePlay>().JumpBtn;
//         jumpButton.AddPointerDownAction(() =>
//         {
//             isJumping = true;
//         });
//         jumpButton.AddPointerUpAction(()=>isJumping = false);
//         
//     }
//
//     private void Update()
//     {
//         Vector2 lookInput = GetProcessedLookInput();;
//         if (Time.timeScale == 0) lookInput = Vector2.zero;
//         AddControlYawInput(lookInput.x * lookSensitivity.x);
//         AddControlPitchInput(lookInput.y * lookSensitivity.y, minPitch, maxPitch);
//         float mouseScrollInput = Input.GetAxisRaw("Mouse ScrollWheel");
//         AddControlZoomInput(mouseScrollInput);
//         HandleCharacterInput();
//     }
//     private void HandleCharacterInput()
//     {
//         PlayerCharacterInputs characterInputs = new PlayerCharacterInputs();
//
//         // Build the CharacterInputs struct
//
//         characterInputs.MoveAxisForward = joystick.Input.y;
//         characterInputs.MoveAxisRight = joystick.Input.x;
// #if UNITY_EDITOR
//         float h = Input.GetAxisRaw("Horizontal");
//         float v = Input.GetAxisRaw("Vertical");
//         characterInputs.MoveAxisForward = v;
//         characterInputs.MoveAxisRight = h;
// #endif
//         characterInputs.CameraRotation = camera.transform.rotation;
//         characterInputs.JumpDown = isJumping;
//         characterInputs.CrouchDown = Input.GetKeyDown(KeyCode.C);
//         characterInputs.CrouchUp = Input.GetKeyUp(KeyCode.C);
//
//         // Apply inputs to character
//         Character.SetInputs(ref characterInputs);
//     }
//     private  void LateUpdate()
//     {
//         UpdateCamera();
//     }
//     private Vector2 GetProcessedLookInput()
//     {
//         Vector2 targetInput;
//         
//         if (_lookPad.IsPressed || _lookPad.LookInput.magnitude >= 0.1f)
//         {
//             targetInput = _lookPad.LookInput * sensitivityMultiplier;
//         }
//         else
//         {
//             targetInput = GetJoystickInput();
//         }
//         currentLookInput = Vector2.Lerp(currentLookInput, targetInput, Time.deltaTime * 13f);
//         return currentLookInput;
//     }
//
//     private Vector2 GetJoystickInput()
//     {
//         Vector2 joystickInput = joystick.Input;
//         if (Mathf.Abs(joystickInput.x) < 0.3f)
//         {
//             joystickInput.x = 0f;
//         }
//         joystickInput.y = 0;
//         joystickInput.x /= 3f;
//         return joystickInput;
//     }
//
//     protected  void OnEnable()
//     {
//         updateCameraSensitivity = param =>
//         {
//             sensitivityMultiplier = DataManager.Ins.GetSensitivity();
//         };
//         EventDispatcher.Ins.RegisterListener(EventID.OnUpdateSetting, updateCameraSensitivity);
//     }
//
//     protected void OnDisable()
//     {
//         EventDispatcher.Ins.RemoveListener(EventID.OnUpdateSetting, updateCameraSensitivity);
//     }
// }