using _Project.Develop.Runtime.Infrastructure.Progress;
using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace _Project.Develop.Runtime.Infrastructure.ConfigLoading
{
    public sealed class ConfigProvider
    {
        private Dictionary<Type, object> _configs = new();
        private readonly IEnumerable<IConfigLoader> _loaders;

        public ConfigProvider(IEnumerable<IConfigLoader> loaders)
        {
            _loaders = loaders;
        }

        public async UniTask LoadAsync(CancellationToken cancelToken, IProgress<float> progress = null)
        {
            ILabelableProgress<float> labelableProgress = progress as ILabelableProgress<float>;
            _configs.Clear();

            for (int i = 0; i < _loaders.Count(); i++)
            {
                await _loaders.ElementAt(i).LoadAsync(AddConfig, cancelToken, progress);
                progress?.Report((float)i / _loaders.Count());
                cancelToken.ThrowIfCancellationRequested();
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
                throw new KeyNotFoundException($"not found key or not finished loading of config of type: {typeof(T).ToString()}");
            }
        }
    }
}
