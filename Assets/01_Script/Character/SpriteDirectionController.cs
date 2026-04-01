using UnityEngine;

namespace EverRPG.Character
{
    /// <summary>
    /// 스프라이트 방향 컨트롤러. 이동 방향에 따라 캐릭터 스프라이트를 전환한다.
    /// 4방향 (앞/뒤/좌/우) 또는 8방향 지원.
    /// </summary>
    public class SpriteDirectionController : MonoBehaviour
    {
        /// <summary> 방향 enum. 스프라이트 시트 인덱스와 매칭. </summary>
        public enum Direction
        {
            Down = 0,   // 앞모습 (카메라를 향함)
            Up = 1,     // 뒷모습 (카메라 반대)
            Left = 2,   // 왼쪽
            Right = 3   // 오른쪽
        }

        [Header("Sprite Renderer")]
        /// <summary> 스프라이트 렌더러 참조 </summary>
        [SerializeField] private SpriteRenderer _spriteRenderer;

        [Header("Direction Sprites")]
        /// <summary> 앞모습 (아래쪽 이동 / 정지 기본) </summary>
        [SerializeField] private Sprite _spriteDown;
        /// <summary> 뒷모습 (위쪽 이동) </summary>
        [SerializeField] private Sprite _spriteUp;
        /// <summary> 왼쪽 (왼쪽 이동) </summary>
        [SerializeField] private Sprite _spriteLeft;
        /// <summary> 오른쪽 (오른쪽 이동) — 없으면 왼쪽을 FlipX로 사용 </summary>
        [SerializeField] private Sprite _spriteRight;

        [Header("Animation (Optional)")]
        /// <summary> Animator 참조 (스프라이트 애니메이션 사용 시) </summary>
        [SerializeField] private Animator _animator;
        /// <summary> Animator 사용 여부. true면 Sprite 직접 교체 대신 Animator 파라미터 사용. </summary>
        [SerializeField] private bool _useAnimator = false;

        [Header("Settings")]
        /// <summary> 좌우 스프라이트 없을 때 FlipX로 대체할지 여부 </summary>
        [SerializeField] private bool _useFlipForRight = true;

        /// <summary> 현재 바라보는 방향 </summary>
        public Direction CurrentDirection { get; private set; } = Direction.Down;

        /// <summary> 마지막 이동 입력값 (외부에서 설정) </summary>
        private Vector2 _lastMoveInput;

        /// <summary>
        /// 이동 입력값으로 방향 업데이트. PlayerController에서 매 프레임 호출.
        /// input.x = 좌우, input.y = 전후 (카메라 기준)
        /// </summary>
        public void UpdateDirection(Vector2 moveInput)
        {
            if (moveInput.sqrMagnitude < 0.01f) return; // 정지 시 마지막 방향 유지

            _lastMoveInput = moveInput;

            // 수평/수직 중 더 큰 축을 기준으로 방향 결정
            if (Mathf.Abs(moveInput.x) > Mathf.Abs(moveInput.y))
            {
                // 좌우 이동이 더 큼
                CurrentDirection = moveInput.x > 0 ? Direction.Right : Direction.Left;
            }
            else
            {
                // 상하 이동이 더 큼
                // 카메라가 위에서 비스듬히 내려다보므로:
                // y > 0 (조이스틱 위) = 캐릭터가 카메라에서 멀어짐 = 뒷모습
                // y < 0 (조이스틱 아래) = 캐릭터가 카메라로 다가옴 = 앞모습
                CurrentDirection = moveInput.y > 0 ? Direction.Up : Direction.Down;
            }

            ApplyDirection();
        }

        /// <summary> 현재 방향에 맞는 스프라이트/애니메이션 적용. </summary>
        private void ApplyDirection()
        {
            if (_useAnimator && _animator != null)
            {
                // Animator 파라미터로 방향 전달
                _animator.SetInteger("Direction", (int)CurrentDirection);
                _animator.SetBool("IsMoving", _lastMoveInput.sqrMagnitude > 0.01f);
                return;
            }

            // 스프라이트 직접 교체
            if (_spriteRenderer == null) return;

            _spriteRenderer.flipX = false;

            switch (CurrentDirection)
            {
                case Direction.Down:
                    if (_spriteDown != null) _spriteRenderer.sprite = _spriteDown;
                    break;
                case Direction.Up:
                    if (_spriteUp != null) _spriteRenderer.sprite = _spriteUp;
                    break;
                case Direction.Left:
                    if (_spriteLeft != null) _spriteRenderer.sprite = _spriteLeft;
                    break;
                case Direction.Right:
                    if (_useFlipForRight && _spriteRight == null)
                    {
                        // 오른쪽 스프라이트 없으면 왼쪽을 뒤집어 사용
                        if (_spriteLeft != null) _spriteRenderer.sprite = _spriteLeft;
                        _spriteRenderer.flipX = true;
                    }
                    else if (_spriteRight != null)
                    {
                        _spriteRenderer.sprite = _spriteRight;
                    }
                    break;
            }
        }

        /// <summary> 정지 상태 설정. 애니메이션을 Idle로 전환. </summary>
        public void SetIdle()
        {
            if (_useAnimator && _animator != null)
                _animator.SetBool("IsMoving", false);
        }
    }
}
