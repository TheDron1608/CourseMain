using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;

namespace _Project.Develop.Runtime.Infrastructure.ConfigLoading
{
    public sealed class ResourceConfigLoader : IConfigLoader
    {
        const string LOADING_MESSAGE = "Loading";

        private readonly string _resPath;
        private readonly Type _type;
        private LoadProgress _loadProgress = new();

        public ResourceConfigLoader(Type type, string resPath)
        {
            _type = type;
            _resPath = resPath;
        }

        public async UniTask LoadAsync(Action<Type, object> loadCallback, CancellationToken cancelToken)
        {
            UnityEngine.Object result = await Resources.LoadAsync<UnityEngine.Object>(_resPath).ToUniTask(progress: _loadProgress, cancellationToken: cancelToken);

            if (result == null) throw new InvalidOperationException("not found res file at path: " + _resPath);

            loadCallback(_type, result);
        }

        public string GetLoadProgressMessage()
        {
            return $"{LOADING_MESSAGE} {_resPath}... {_loadProgress.GetProgressMessage()}";
        }

        public float GetLoadProgress()
        {
            return _loadProgress.ProgressValue;
        }
    }
}
