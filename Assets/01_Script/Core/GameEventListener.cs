using UnityEngine;
using UnityEngine.Events;

namespace EverRPG.Core
{
    /// <summary> GameEvent를 구독하는 MonoBehaviour 컴포넌트. Inspector에서 이벤트와 응답을 연결한다. </summary>
    public class GameEventListener : MonoBehaviour
    {
        // 구독할 SO 이벤트
        [SerializeField] private GameEvent _event;
        // 이벤트 발생 시 실행할 UnityEvent
        [SerializeField] private UnityEvent _response;

        private void OnEnable() => _event?.RegisterListener(this);
        private void OnDisable() => _event?.UnregisterListener(this);

        public void OnEventRaised() => _response?.Invoke();
    }
}
