using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using VContainer;

namespace _Project.Develop.Runtime.Infrastructure.SceneManagement
{
    public interface ISceneLoading
    {
        public UniTask LoadAsync(string sceneName, CancellationToken cancelToken, Action<IContainerBuilder> extraArgs = default, IProgress<float> progress = default);
    }
}
