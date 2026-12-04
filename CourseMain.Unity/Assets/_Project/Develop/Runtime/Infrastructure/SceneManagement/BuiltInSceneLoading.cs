using _Project.Develop.Runtime.Infrastructure.Progress;
using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;
using VContainer;
using VContainer.Unity;

namespace _Project.Develop.Runtime.Infrastructure.SceneManagement
{
    public sealed class BuiltInSceneLoading : ISceneLoading, IDisposable
    {
        const string PROGRESS_LABEL = "Loading scene";

        private IDisposable _extraArgs = null;

        public void Dispose()
        {
            _extraArgs?.Dispose();
        }

        public async UniTask<Scene> LoadAsync(string sceneName, CancellationToken cancelToken, Action<IContainerBuilder> extraArgs = null, IProgress<float> progress = null)
        {
            if (progress is ILabelableProgress<float> labelableProgress) labelableProgress.SetLabel($"{PROGRESS_LABEL} {sceneName}"); 

            if (extraArgs == null)
            {
                await SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive)
                    .ToUniTask(progress: progress, cancellationToken: cancelToken);
                return SceneManager.GetSceneByName(sceneName);
            }
            else
            {
                if (_extraArgs != null) throw new InvalidOperationException("trying to load multiple scenes, that is not allowed to prevent multiple LifeTimeScope enqeues");
                _extraArgs = LifetimeScope.Enqueue(extraArgs);

                try
                {
                    await SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive)
                        .ToUniTask(progress: progress, cancellationToken: cancelToken);
                    return SceneManager.GetSceneByName(sceneName);
                }
                finally
                {
                    _extraArgs.Dispose();
                    _extraArgs = null;
                }
            }
        }

        public async UniTask UnloadSceneAsync(string sceneName)
        {
            await SceneManager.UnloadSceneAsync(sceneName).ToUniTask(cancellationToken: Application.exitCancellationToken);
        }
    }
}
