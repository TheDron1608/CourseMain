using _Project.Develop.Runtime.Infrastructure.Progress;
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

        public ResourceConfigLoader(Type type, string resPath)
        {
            _type = type;
            _resPath = resPath;
        }

        public async UniTask LoadAsync(Action<Type, object> loadCallback, CancellationToken cancelToken, IProgress<float> progress)
        {
            if (progress is ILabelableProgress<float> labelableProgress) labelableProgress.SetLabel($"{LOADING_MESSAGE} \"{_resPath}\"");

            UnityEngine.Object result = await Resources.LoadAsync<UnityEngine.Object>(_resPath).ToUniTask(cancellationToken: cancelToken);

            if (result == null) throw new InvalidOperationException("not found res file at path: " + _resPath);

            loadCallback(_type, result);
        }
    }
}
