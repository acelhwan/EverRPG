using UnityEngine;

namespace EverRPG.GlobeView
{
    /// <summary>
    /// 글로브 뷰 고정 카메라. 플레이어를 항상 화면 중앙에 고정.
    /// 카메라 각도/거리/줌 전부 고정. 회전 없음.
    /// 쿼터뷰 사선 앵글로 내려다봄.
    /// </summary>
    public class GlobeCamera : MonoBehaviour
    {
        [Header("Target")]
        /// <summary> 추적 대상 (플레이어) </summary>
        [SerializeField] private Transform _target;

        [Header("Camera Offset")]
        /// <summary> 플레이어 기준 카메라 오프셋 (쿼터뷰 사선 위치) </summary>
        [SerializeField] private Vector3 _offset = new Vector3(0f, 8f, -6f);

        [Header("Follow")]
        /// <summary> 카메라 추적 부드러움. 높을수록 즉각 반응. </summary>
        [SerializeField] private float _smoothSpeed = 15f;

        private void Start()
        {
            // Player 태그로 자동 찾기
            if (_target == null)
            {
                var player = GameObject.FindWithTag("Player");
                if (player != null)
                    _target = player.transform;
            }

            // 초기 위치 즉시 설정
            if (_target != null)
                transform.position = _target.position + _offset;
        }

        private void LateUpdate()
        {
            if (_target == null) return;

            // 목표 위치 = 플레이어 + 고정 오프셋
            Vector3 targetPos = _target.position + _offset;

            // 부드러운 추적
            transform.position = Vector3.Lerp(transform.position, targetPos,
                _smoothSpeed * Time.deltaTime);

            // 항상 플레이어를 바라봄
            transform.LookAt(_target.position + Vector3.up * 1f);
        }
    }
}
