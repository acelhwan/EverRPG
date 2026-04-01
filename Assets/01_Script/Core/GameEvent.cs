using System.Collections.Generic;
using UnityEngine;

namespace EverRPG.Core
{
    /// <summary> ScriptableObject 기반 이벤트 채널. 시스템 간 느슨한 결합을 위한 옵저버 패턴 구현. </summary>
    [CreateAssetMenu(menuName = "EverRPG/Events/Game Event")]
    public class GameEvent : ScriptableObject
    {
        private readonly List<GameEventListener> _listeners = new();

        /// <summary> 이벤트를 발생시켜 등록된 모든 리스너에게 알린다. </summary>
        public void Raise()
        {
            for (int i = _listeners.Count - 1; i >= 0; i--)
                _listeners[i].OnEventRaised();
        }

        /// <summary> 리스너를 등록한다. 중복 등록 방지. </summary>
        public void RegisterListener(GameEventListener listener)
        {
            if (!_listeners.Contains(listener))
                _listeners.Add(listener);
        }

        /// <summary> 리스너를 해제한다. </summary>
        public void UnregisterListener(GameEventListener listener)
        {
            _listeners.Remove(listener);
        }
    }
}
