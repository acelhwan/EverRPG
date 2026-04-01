using UnityEngine;

namespace AcelRPG.Character
{
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(DamageReceiver))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float _moveSpeed = 5f;
        [SerializeField] private float _rotationSpeed = 10f;
        [SerializeField] private float _gravity = -20f;
        [SerializeField] private float _jumpHeight = 2f;

        private CharacterController _controller;
        private Transform _cameraTransform;
        private Vector2 _moveInput;
        private float _verticalVelocity;
        private bool _jumpRequested;

        public bool IsGrounded => _controller.isGrounded;
        public bool IsMoving => _moveInput.sqrMagnitude > 0.01f;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
        }

        private void Start()
        {
            _cameraTransform = Camera.main.transform;
        }

        private void Update()
        {
            ApplyGravityAndJump();
            ApplyMovement();
        }

        public void SetMoveInput(Vector2 input)
        {
            _moveInput = input;
        }

        public void RequestJump()
        {
            if (_controller.isGrounded)
                _jumpRequested = true;
        }

        private void ApplyGravityAndJump()
        {
            if (_controller.isGrounded && _verticalVelocity < 0)
                _verticalVelocity = -2f;

            if (_jumpRequested && _controller.isGrounded)
            {
                _verticalVelocity = Mathf.Sqrt(_jumpHeight * -2f * _gravity);
                _jumpRequested = false;
            }

            _verticalVelocity += _gravity * Time.deltaTime;
        }

        private void ApplyMovement()
        {
            Vector3 move = Vector3.zero;

            if (_moveInput.sqrMagnitude > 0.01f)
            {
                Vector3 forward = _cameraTransform.forward;
                Vector3 right = _cameraTransform.right;
                forward.y = 0f;
                right.y = 0f;
                forward.Normalize();
                right.Normalize();

                move = forward * _moveInput.y + right * _moveInput.x;
                move = move.normalized;

                Quaternion targetRotation = Quaternion.LookRotation(move);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation, targetRotation,
                    _rotationSpeed * Time.deltaTime);
            }

            move = move * _moveSpeed + Vector3.up * _verticalVelocity;
            _controller.Move(move * Time.deltaTime);
        }
    }
}
