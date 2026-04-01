using System.Collections.Generic;
using UnityEngine;

namespace AcelRPG.Core
{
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

    [CreateAssetMenu(menuName = "AcelRPG/Events/Int Event")]
    public class IntEvent : GameEvent<int> { }

    [CreateAssetMenu(menuName = "AcelRPG/Events/String Event")]
    public class StringEvent : GameEvent<string> { }
}
