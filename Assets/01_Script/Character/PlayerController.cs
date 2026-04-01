using UnityEngine;

namespace EverRPG.Character
{
    /// <summary> 플레이어 이동 제어. 가상 조이스틱 입력을 받아 카메라 기준 방향으로 이동. </summary>
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(DamageReceiver))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float _moveSpeed = 5f;
        [SerializeField] private float _rotationSpeed = 10f;
        [SerializeField] private float _gravity = -20f;
        [SerializeField] private float _jumpHeight = 2f;

        [Header("Sprite")]
        /// <summary> 스프라이트 방향 컨트롤러 (2D 캐릭터용) </summary>
        [SerializeField] private SpriteDirectionController _spriteDirection;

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

        /// <summary> 조이스틱 UI에서 호출. 입력값 범위 [-1, 1]. </summary>
        public void SetMoveInput(Vector2 input)
        {
            _moveInput = input;
        }

        /// <summary> 점프 요청. 지면에 있을 때만 실행. </summary>
        public void RequestJump()
        {
            if (_controller.isGrounded)
                _jumpRequested = true;
        }

        // 중력 적용 + 점프 처리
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

        // 카메라 기준 이동 방향 계산 + 캐릭터 회전 + 이동 실행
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

            // 스프라이트 방향 업데이트
            if (_spriteDirection != null)
            {
                if (_moveInput.sqrMagnitude > 0.01f)
                    _spriteDirection.UpdateDirection(_moveInput);
                else
                    _spriteDirection.SetIdle();
            }
        }
    }
}
