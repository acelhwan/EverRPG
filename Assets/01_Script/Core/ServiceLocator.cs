// Assets/Scripts/Core/ServiceLocator.cs
using System;
using System.Collections.Generic;

namespace AcelRPG.Core
{
    /// <summary> 서비스 로케이터 — 전역 서비스 레지스트리. DI 컨테이너 대체용. </summary>
    public static class ServiceLocator
    {
        private static readonly Dictionary<Type, object> _services = new();

        /// <summary> 서비스 인터페이스에 구현체를 등록한다. 동일 타입 재등록 시 덮어쓴다. </summary>
        public static void Register<T>(T service) where T : class
        {
            _services[typeof(T)] = service;
        }

        /// <summary> 등록된 서비스를 조회한다. 미등록 시 InvalidOperationException 발생. </summary>
        public static T Get<T>() where T : class
        {
            if (!_services.TryGetValue(typeof(T), out var service))
                throw new InvalidOperationException(
                    $"Service {typeof(T).Name} not registered.");
            return (T)service;
        }

        /// <summary> 등록된 모든 서비스를 초기화한다. 테스트용. </summary>
        public static void Reset()
        {
            _services.Clear();
        }
    }
}
