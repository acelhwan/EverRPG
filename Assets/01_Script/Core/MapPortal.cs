using UnityEngine;
using AcelRPG.Data;

namespace AcelRPG.Core
{
    /// <summary> 맵 포탈. 플레이어가 접근하면 다른 맵으로 이동시킨다. </summary>
    public class MapPortal : MonoBehaviour
    {
        [Header("Portal Settings")]
        /// <summary> 이동할 목적지 맵 </summary>
        [SerializeField] private MapData _targetMap;
        /// <summary> 목적지 맵에서의 도착 위치 </summary>
        [SerializeField] private Vector3 _arrivalPosition;
        /// <summary> 상호작용 범위 </summary>
        [SerializeField] private float _interactionRange = 2f;
        /// <summary> 자동 이동 여부 (true: 접근 시 자동, false: 상호작용 버튼 필요) </summary>
        [SerializeField] private bool _autoTransfer = true;

        private SceneLoader _sceneLoader;

        private void Start()
        {
            _sceneLoader = FindObjectOfType<SceneLoader>();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!_autoTransfer) return;
            if (!other.CompareTag("Player")) return;
            Transfer();
        }

        /// <summary> 맵 이동 실행. 수동 상호작용 시 외부에서 호출. </summary>
        public void Transfer()
        {
            if (_sceneLoader == null) return;
            _sceneLoader.LoadMap(_targetMap, _arrivalPosition);
        }
    }
}
