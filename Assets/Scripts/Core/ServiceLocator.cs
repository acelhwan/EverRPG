// Assets/Scripts/Core/ServiceLocator.cs
using System;
using System.Collections.Generic;

namespace AcelRPG.Core
{
    public static class ServiceLocator
    {
        private static readonly Dictionary<Type, object> _services = new();

        public static void Register<T>(T service) where T : class
        {
            _services[typeof(T)] = service;
        }

        public static T Get<T>() where T : class
        {
            if (!_services.TryGetValue(typeof(T), out var service))
                throw new InvalidOperationException(
                    $"Service {typeof(T).Name} not registered.");
            return (T)service;
        }

        public static void Reset()
        {
            _services.Clear();
        }
    }
}
