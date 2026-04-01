using UnityEngine;

namespace EverRPG.GlobeView
{
    /// <summary> 글로브 뷰 설정 SO. 구면 곡률 파라미터를 관리. </summary>
    [CreateAssetMenu(menuName = "EverRPG/Settings/Globe Settings")]
    public class GlobeSettings : ScriptableObject
    {
        [Header("Curvature")]
        [Tooltip("Virtual sphere radius. Larger = gentler curve, smaller = sharper curve")]
        // 가상 구 반경. 클수록 완만, 작을수록 급격한 곡률
        public float globeRadius = 300f;

        [Header("Distance")]
        [Tooltip("Distance from camera where curvature starts")]
        // 곡률 적용이 시작되는 카메라 거리. 이 안쪽은 평면으로 보임
        public float curveStartDistance = 10f;
    }
}
