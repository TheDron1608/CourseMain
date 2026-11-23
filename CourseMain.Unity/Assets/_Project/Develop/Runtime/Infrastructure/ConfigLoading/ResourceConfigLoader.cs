using System;
using UnityEngine;

namespace _Project.Develop.Runtime.Infrastructure.ConfigLoading
{
    public sealed class ResourceConfigLoader : IConfigLoader
    {
        private readonly string _resPath;
        private readonly Type _type;

        public ResourceConfigLoader(Type type, string resPath)
        {
            _type = type;
            _resPath = resPath;
        }

        public void Load(Action<Type, object> loadCallback)
        {
            UnityEngine.Object result = Resources.Load<UnityEngine.Object>(_resPath);

            if (result == null) throw new InvalidOperationException("not found res file at path: " + _resPath);

            loadCallback(_type, result);
        }
    }
}
