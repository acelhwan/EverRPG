using UnityEngine;

namespace AcelRPG.GlobeView
{
    [CreateAssetMenu(menuName = "AcelRPG/Settings/Globe Settings")]
    public class GlobeSettings : ScriptableObject
    {
        [Header("Curvature")]
        [Tooltip("Virtual sphere radius. Larger = gentler curve, smaller = sharper curve")]
        public float globeRadius = 300f;

        [Header("Distance")]
        [Tooltip("Distance from camera where curvature starts")]
        public float curveStartDistance = 10f;
    }
}
