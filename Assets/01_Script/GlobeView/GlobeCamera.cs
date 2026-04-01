using UnityEngine;

namespace EverRPG.GlobeView
{
    /// <summary>
    /// 글로브 뷰 3인칭 카메라. 플레이어를 따라가며 구면 맵 위에서 자연스럽게 회전.
    /// 모바일 터치(드래그 회전, 핀치 줌) + 전투 줌인을 지원.
    /// </summary>
    public class GlobeCamera : MonoBehaviour
    {
        [Header("Target")]
        /// <summary> 추적 대상 (플레이어) </summary>
        [SerializeField] private Transform _target;

        [Header("Distance")]
        /// <summary> 기본 카메라 거리 </summary>
        [SerializeField] private float _defaultDistance = 10f;
        /// <summary> 최소 줌 거리 </summary>
        [SerializeField] private float _minDistance = 5f;
        /// <summary> 최대 줌 거리 </summary>
        [SerializeField] private float _maxDistance = 20f;
        /// <summary> 전투 시 줌인 거리 </summary>
        [SerializeField] private float _combatDistance = 7f;
        /// <summary> 줌 속도 </summary>
        [SerializeField] private float _zoomSpeed = 5f;

        [Header("Rotation")]
        /// <summary> 수평 회전 속도 </summary>
        [SerializeField] private float _horizontalSpeed = 120f;
        /// <summary> 수직 회전 속도 </summary>
        [SerializeField] private float _verticalSpeed = 80f;
        /// <summary> 최소 수직 각도 (아래쪽 제한) </summary>
        [SerializeField] private float _minVerticalAngle = 10f;
        /// <summary> 최대 수직 각도 (위쪽 제한) </summary>
        [SerializeField] private float _maxVerticalAngle = 70f;
        /// <summary> 초기 수직 각도 </summary>
        [SerializeField] private float _defaultVerticalAngle = 35f;

        [Header("Follow")]
        /// <summary> 카메라 추적 부드러움 (낮을수록 딜레이) </summary>
        [SerializeField] private float _followSmoothness = 8f;
        /// <summary> 타겟 높이 오프셋 (캐릭터 머리 위) </summary>
        [SerializeField] private float _targetHeightOffset = 1.5f;

        [Header("Collision")]
        /// <summary> 카메라 충돌 감지 레이어 </summary>
        [SerializeField] private LayerMask _collisionMask;
        /// <summary> 충돌 시 카메라 오프셋 </summary>
        [SerializeField] private float _collisionOffset = 0.2f;

        // 현재 상태
        private float _currentDistance;
        private float _targetDistance;
        private float _horizontalAngle;
        private float _verticalAngle;
        private Vector3 _smoothedPosition;
        private bool _isInCombat;

        // 터치 입력
        private bool _isDragging;
        private Vector2 _lastTouchPos;
        private float _lastPinchDistance;

        private void Awake()
        {
            _currentDistance = _defaultDistance;
            _targetDistance = _defaultDistance;
            _verticalAngle = _defaultVerticalAngle;
        }

        private void Start()
        {
            if (_target == null)
            {
                // Player 태그로 자동 찾기
                var player = GameObject.FindWithTag("Player");
                if (player != null)
                    _target = player.transform;
            }

            if (_target != null)
                _smoothedPosition = _target.position;
        }

        private void LateUpdate()
        {
            if (_target == null) return;

            HandleInput();
            UpdateDistance();
            UpdateCameraPosition();
        }

        /// <summary> 전투 모드 설정. true면 카메라 줌인. </summary>
        public void SetCombatMode(bool inCombat)
        {
            _isInCombat = inCombat;
            _targetDistance = inCombat ? _combatDistance : _defaultDistance;
        }

        /// <summary> 외부에서 카메라 회전값 설정 (조이스틱 등). </summary>
        public void SetRotationInput(float horizontal, float vertical)
        {
            _horizontalAngle += horizontal * _horizontalSpeed * Time.deltaTime;
            _verticalAngle -= vertical * _verticalSpeed * Time.deltaTime;
            _verticalAngle = Mathf.Clamp(_verticalAngle, _minVerticalAngle, _maxVerticalAngle);
        }

        #region Input Handling

        private void HandleInput()
        {
            #if UNITY_EDITOR || UNITY_STANDALONE
            HandleMouseInput();
            #else
            HandleTouchInput();
            #endif
        }

        /// <summary> 에디터/PC용 마우스 입력 처리 </summary>
        private void HandleMouseInput()
        {
            // 우클릭 드래그로 회전
            if (Input.GetMouseButton(1))
            {
                float mouseX = Input.GetAxis("Mouse X");
                float mouseY = Input.GetAxis("Mouse Y");
                _horizontalAngle += mouseX * _horizontalSpeed * Time.deltaTime;
                _verticalAngle -= mouseY * _verticalSpeed * Time.deltaTime;
                _verticalAngle = Mathf.Clamp(_verticalAngle, _minVerticalAngle, _maxVerticalAngle);
            }

            // 스크롤 휠로 줌
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (Mathf.Abs(scroll) > 0.01f)
            {
                _targetDistance -= scroll * _zoomSpeed * 10f;
                _targetDistance = Mathf.Clamp(_targetDistance, _minDistance, _maxDistance);
            }
        }

        /// <summary> 모바일 터치 입력 처리 (드래그 회전 + 핀치 줌) </summary>
        private void HandleTouchInput()
        {
            if (Input.touchCount == 1)
            {
                // 한 손가락: 회전
                Touch touch = Input.GetTouch(0);

                // HUD 영역 터치 무시 (화면 하단 30%)
                if (touch.position.y < Screen.height * 0.3f) return;

                if (touch.phase == TouchPhase.Began)
                {
                    _isDragging = true;
                    _lastTouchPos = touch.position;
                }
                else if (touch.phase == TouchPhase.Moved && _isDragging)
                {
                    Vector2 delta = touch.position - _lastTouchPos;
                    _horizontalAngle += delta.x * _horizontalSpeed * 0.01f;
                    _verticalAngle -= delta.y * _verticalSpeed * 0.01f;
                    _verticalAngle = Mathf.Clamp(_verticalAngle, _minVerticalAngle, _maxVerticalAngle);
                    _lastTouchPos = touch.position;
                }
                else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                {
                    _isDragging = false;
                }
            }
            else if (Input.touchCount == 2)
            {
                // 두 손가락: 핀치 줌
                _isDragging = false;
                Touch touch0 = Input.GetTouch(0);
                Touch touch1 = Input.GetTouch(1);

                float currentPinchDist = Vector2.Distance(touch0.position, touch1.position);

                if (touch1.phase == TouchPhase.Began)
                {
                    _lastPinchDistance = currentPinchDist;
                }
                else if (touch0.phase == TouchPhase.Moved || touch1.phase == TouchPhase.Moved)
                {
                    float pinchDelta = currentPinchDist - _lastPinchDistance;
                    _targetDistance -= pinchDelta * _zoomSpeed * 0.01f;
                    _targetDistance = Mathf.Clamp(_targetDistance, _minDistance, _maxDistance);
                    _lastPinchDistance = currentPinchDist;
                }
            }
            else
            {
                _isDragging = false;
            }
        }

        #endregion

        #region Camera Position

        private void UpdateDistance()
        {
            // 부드러운 줌 전환
            _currentDistance = Mathf.Lerp(_currentDistance, _targetDistance, Time.deltaTime * _zoomSpeed);
        }

        private void UpdateCameraPosition()
        {
            // 타겟 위치 (높이 오프셋 적용)
            Vector3 targetPos = _target.position + Vector3.up * _targetHeightOffset;

            // 부드러운 추적
            _smoothedPosition = Vector3.Lerp(_smoothedPosition, targetPos,
                Time.deltaTime * _followSmoothness);

            // 구면 좌표 → 카메라 오프셋 계산
            float radH = _horizontalAngle * Mathf.Deg2Rad;
            float radV = _verticalAngle * Mathf.Deg2Rad;

            Vector3 offset = new Vector3(
                Mathf.Sin(radH) * Mathf.Cos(radV),
                Mathf.Sin(radV),
                -Mathf.Cos(radH) * Mathf.Cos(radV)
            ) * _currentDistance;

            Vector3 desiredPosition = _smoothedPosition + offset;

            // 충돌 감지 — 카메라가 벽 뒤로 가지 않도록
            float actualDistance = _currentDistance;
            if (_collisionMask != 0)
            {
                Vector3 direction = (desiredPosition - _smoothedPosition).normalized;
                if (Physics.Raycast(_smoothedPosition, direction, out RaycastHit hit,
                    _currentDistance, _collisionMask))
                {
                    actualDistance = hit.distance - _collisionOffset;
                    actualDistance = Mathf.Max(actualDistance, _minDistance * 0.5f);
                }
            }

            // 최종 위치 적용
            Vector3 finalPosition = _smoothedPosition + offset.normalized * actualDistance;
            transform.position = finalPosition;

            // 타겟을 바라보기
            transform.LookAt(_smoothedPosition);
        }

        #endregion
    }
}
