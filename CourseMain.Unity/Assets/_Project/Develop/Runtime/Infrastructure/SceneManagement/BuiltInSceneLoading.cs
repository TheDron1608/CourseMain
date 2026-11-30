using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine.SceneManagement;
using VContainer;
using VContainer.Unity;

namespace _Project.Develop.Runtime.Infrastructure.SceneManagement
{
    public sealed class BuiltInSceneLoading : ISceneLoading, IDisposable
    {
        private IDisposable _extraArgs = null;

        public void Dispose()
        {
            _extraArgs?.Dispose();
        }

        public async UniTask LoadAsync(string sceneName, CancellationToken cancelToken, Action<IContainerBuilder> extraArgs = null, IProgress<float> progress = null)
        {
            if (extraArgs == null)
            {
                await SceneManager.LoadSceneAsync(sceneName)
                    .ToUniTask(progress: progress, cancellationToken: cancelToken);
            }
            else
            {
                if (_extraArgs != null) throw new InvalidOperationException("trying to load multiple scenes, that is not allowed to prevent multiple LifeTimeScope enqeues");
                _extraArgs = LifetimeScope.Enqueue(extraArgs);

                try
                {
                    await SceneManager.LoadSceneAsync(sceneName)
                        .ToUniTask(progress: progress, cancellationToken: cancelToken);
                }
                finally
                {
                    _extraArgs.Dispose();
                    _extraArgs = null;
                }
            }
        }
    }
}
