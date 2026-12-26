using UnityEngine;
using UnityEngine.InputSystem;

namespace GhibliRPG.Player
{
    /// <summary>
    /// Smooth third-person orbit camera with zoom and wall collision avoidance.
    /// </summary>
    public class ThirdPersonCamera : MonoBehaviour
    {
        [Header("Target")]
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 targetOffset = new Vector3(0f, 1.5f, 0f);

        [Header("Orbit")]
        [SerializeField] private float distance = 5.5f;
        [SerializeField] private float minDistance = 2.0f;
        [SerializeField] private float maxDistance = 10.0f;
        [SerializeField] private float sensitivity = 0.15f;
        [SerializeField] private float zoomSpeed = 0.5f;
        [SerializeField] private float minPitch = -25f;
        [SerializeField] private float maxPitch = 70f;

        [Header("Smoothing & Collision")]
        [SerializeField] private float positionSmoothTime = 0.05f;
        [SerializeField] private float collisionRadius = 0.25f;
        [SerializeField] private LayerMask collisionLayers = ~0;

        private float _yaw;
        private float _pitch = 15f;
        private Vector3 _currentVelocity;
        private InputAction _lookAction;
        private InputAction _zoomAction;

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
        }

        private void Awake()
        {
            _lookAction = new InputAction("Look", InputActionType.Value, "<Pointer>/delta");
            _zoomAction = new InputAction("Zoom", InputActionType.Value, "<Mouse>/scroll/y");
        }

        private void OnEnable()
        {
            _lookAction.Enable();
            _zoomAction.Enable();
            LockCursor(true);
        }

        private void OnDisable()
        {
            _lookAction.Disable();
            _zoomAction.Disable();
            LockCursor(false);
        }

        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                LockCursor(Cursor.lockState != CursorLockMode.Locked);
            }

            if (Cursor.lockState != CursorLockMode.Locked)
            {
                if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
                {
                    LockCursor(true);
                }
                return;
            }

            Vector2 lookDelta = _lookAction.ReadValue<Vector2>();
            _yaw += lookDelta.x * sensitivity;
            _pitch -= lookDelta.y * sensitivity;
            _pitch = Mathf.Clamp(_pitch, minPitch, maxPitch);

            float scroll = _zoomAction.ReadValue<float>();
            if (Mathf.Abs(scroll) > 0.01f)
            {
                distance = Mathf.Clamp(distance - Mathf.Sign(scroll) * zoomSpeed, minDistance, maxDistance);
            }
        }

        private void LateUpdate()
        {
            if (target == null) return;

            Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0f);
            Vector3 focusPoint = target.position + targetOffset;
            Vector3 desiredDirection = rotation * Vector3.back;

            float actualDistance = distance;
            if (Physics.SphereCast(focusPoint, collisionRadius, desiredDirection, out RaycastHit hit, distance, collisionLayers, QueryTriggerInteraction.Ignore))
            {
                if (!hit.transform.IsChildOf(target))
                {
                    actualDistance = Mathf.Max(0.5f, hit.distance - 0.1f);
                }
            }

            Vector3 desiredPosition = focusPoint + desiredDirection * actualDistance;
            transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref _currentVelocity, positionSmoothTime);
            transform.LookAt(focusPoint);
        }

        private static void LockCursor(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}
