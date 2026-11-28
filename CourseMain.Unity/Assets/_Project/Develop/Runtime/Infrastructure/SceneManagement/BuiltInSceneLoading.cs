using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine.SceneManagement;

namespace _Project.Develop.Runtime.Infrastructure.SceneManagement
{
    public sealed class BuiltInSceneLoading : ISceneLoading
    {
        public UniTask LoadAsync(string sceneName, CancellationToken cancelToken, IProgress<float> progress = null)
        {
            return SceneManager.LoadSceneAsync(sceneName)
                .ToUniTask(progress: progress, cancellationToken: cancelToken);
        }
    }
}
