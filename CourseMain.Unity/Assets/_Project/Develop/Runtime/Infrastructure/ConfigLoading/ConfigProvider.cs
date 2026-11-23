using System;
using System.Collections.Generic;

namespace _Project.Develop.Runtime.Infrastructure.ConfigLoading
{
    public sealed class ConfigProvider
    {
        private Dictionary<Type, object> _configs = new();
        private readonly IEnumerable<IConfigLoader> _loaders;

        public ConfigProvider(IEnumerable<IConfigLoader> loaders)
        {
            _loaders = loaders;
            Load();
        }

        public void Load()
        {
            _configs.Clear();

            foreach (var loader in _loaders)
            {
                loader.Load(AddConfig);
            }
        }

        private void AddConfig(Type t, object config)
        {
            if (!_configs.TryAdd(t, config))
            {
                throw new InvalidOperationException("trying add already occured type key: " + t.ToString());
            }
        }

        public T GetConfig<T>() where T : class
        {
            if (_configs.TryGetValue(typeof(T), out object result))
            {
                return result as T;
            }
            else
            {
                throw new KeyNotFoundException("not found key for config of type: " + typeof(T).ToString());
            }
        }
    }
}
