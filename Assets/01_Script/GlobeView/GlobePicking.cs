using UnityEngine;

namespace AcelRPG.GlobeView
{
    public class GlobePicking : MonoBehaviour
    {
        [SerializeField] private GlobeSettings _settings;
        [SerializeField] private Camera _camera;
        [SerializeField] private LayerMask _groundLayer;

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
