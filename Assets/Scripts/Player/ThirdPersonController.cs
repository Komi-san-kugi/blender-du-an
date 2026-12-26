using UnityEngine;
using UnityEngine.InputSystem;

namespace GhibliRPG.Player
{
    /// <summary>
    /// Camera-relative third-person character controller with walk, sprint, jump, and optional Animator hooks.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class ThirdPersonController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float walkSpeed = 4.5f;
        [SerializeField] private float sprintSpeed = 7.5f;
        [SerializeField] private float rotationSmoothTime = 0.1f;

        [Header("Jump & Gravity")]
        [SerializeField] private float jumpHeight = 1.6f;
        [SerializeField] private float gravity = -20f;
        [SerializeField] private float groundedVerticalVelocity = -2f;

        [Header("References")]
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private Animator animator;

        private CharacterController _controller;
        private float _verticalVelocity;
        private float _rotationVelocity;

        private InputAction _moveAction;
        private InputAction _sprintAction;
        private InputAction _jumpAction;

        private static readonly int AnimSpeedHash = Animator.StringToHash("Speed");
        private static readonly int AnimGroundedHash = Animator.StringToHash("IsGrounded");
        private static readonly int AnimJumpHash = Animator.StringToHash("Jump");

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            if (cameraTransform == null && Camera.main != null)
            {
                cameraTransform = Camera.main.transform;
            }

            if (animator == null)
            {
                animator = GetComponentInChildren<Animator>();
            }

            _moveAction = new InputAction("Move", InputActionType.Value);
            _moveAction.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");

            _sprintAction = new InputAction("Sprint", InputActionType.Button, "<Keyboard>/leftShift");
            _jumpAction = new InputAction("Jump", InputActionType.Button, "<Keyboard>/space");
        }

        private void OnEnable()
        {
            _moveAction.Enable();
            _sprintAction.Enable();
            _jumpAction.Enable();
        }

        private void OnDisable()
        {
            _moveAction.Disable();
            _sprintAction.Disable();
            _jumpAction.Disable();
        }

        private void Update()
        {
            HandleMovement();
        }

        private void HandleMovement()
        {
            bool isGrounded = _controller.isGrounded;
            if (isGrounded && _verticalVelocity < 0f)
            {
                _verticalVelocity = groundedVerticalVelocity;
            }

            Vector2 input = _moveAction.ReadValue<Vector2>();
            Vector3 inputDir = new Vector3(input.x, 0f, input.y).normalized;

            float targetSpeed = 0f;
            if (inputDir.sqrMagnitude >= 0.01f)
            {
                bool isSprinting = _sprintAction.IsPressed();
                targetSpeed = isSprinting ? sprintSpeed : walkSpeed;

                float camYaw = cameraTransform != null ? cameraTransform.eulerAngles.y : 0f;
                float targetAngle = Mathf.Atan2(inputDir.x, inputDir.z) * Mathf.Rad2Deg + camYaw;
                float smoothedAngle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref _rotationVelocity, rotationSmoothTime);

                transform.rotation = Quaternion.Euler(0f, smoothedAngle, 0f);
                Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
                _controller.Move(moveDir.normalized * (targetSpeed * Time.deltaTime));
            }

            if (isGrounded && _jumpAction.WasPressedThisFrame())
            {
                _verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
                if (animator != null)
                {
                    animator.SetTrigger(AnimJumpHash);
                }
            }

            _verticalVelocity += gravity * Time.deltaTime;
            _controller.Move(new Vector3(0f, _verticalVelocity, 0f) * Time.deltaTime);

            if (animator != null)
            {
                animator.SetFloat(AnimSpeedHash, targetSpeed, 0.1f, Time.deltaTime);
                animator.SetBool(AnimGroundedHash, isGrounded);
            }
        }
    }
}
