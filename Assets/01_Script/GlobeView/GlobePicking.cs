using UnityEngine;

namespace EverRPG.GlobeView
{
    /// <summary> 글로브 뷰 터치 피킹. 화면 터치를 평면 월드 좌표로 변환. Globe Transform은 렌더링 전용이므로 역변환 불필요. </summary>
    public class GlobePicking : MonoBehaviour
    {
        [SerializeField] private GlobeSettings _settings;
        [SerializeField] private Camera _camera;
        [SerializeField] private LayerMask _groundLayer;

        /// <summary> 화면 좌표를 월드 좌표로 변환. 평면 물리 세계에서 레이캐스트 수행. </summary>
        public bool ScreenToWorldPosition(Vector2 screenPos, out Vector3 worldPos)
        {
            Ray ray = _camera.ScreenPointToRay(screenPos);
            if (Physics.Raycast(ray, out RaycastHit hit, 500f, _groundLayer))
            {
                worldPos = hit.point;
                return true;
            }
            worldPos = Vector3.zero;
            return false;
        }
    }
}
