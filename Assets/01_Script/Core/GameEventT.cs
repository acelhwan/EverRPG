using System.Collections.Generic;
using UnityEngine;

namespace AcelRPG.Core
{
    /// <summary> 제네릭 타입 데이터를 전달하는 SO 이벤트 채널. Action&lt;T&gt; 기반. </summary>
    public abstract class GameEvent<T> : ScriptableObject
    {
        private readonly List<System.Action<T>> _listeners = new();

        public void Raise(T value)
        {
            for (int i = _listeners.Count - 1; i >= 0; i--)
                _listeners[i]?.Invoke(value);
        }

        public void RegisterListener(System.Action<T> listener)
        {
            if (!_listeners.Contains(listener))
                _listeners.Add(listener);
        }

        public void UnregisterListener(System.Action<T> listener)
        {
            _listeners.Remove(listener);
        }
    }

    /// <summary> int 값을 전달하는 이벤트 (예: 데미지 수치, 골드 변경량) </summary>
    [CreateAssetMenu(menuName = "AcelRPG/Events/Int Event")]
    public class IntEvent : GameEvent<int> { }

    /// <summary> string 값을 전달하는 이벤트 (예: 시스템 메시지, NPC 대사) </summary>
    [CreateAssetMenu(menuName = "AcelRPG/Events/String Event")]
    public class StringEvent : GameEvent<string> { }
}
