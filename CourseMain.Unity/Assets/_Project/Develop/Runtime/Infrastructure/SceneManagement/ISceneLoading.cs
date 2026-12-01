using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine.SceneManagement;
using VContainer;

namespace _Project.Develop.Runtime.Infrastructure.SceneManagement
{
    public interface ISceneLoading
    {
        public UniTask<Scene> LoadAsync(string sceneName, CancellationToken cancelToken, Action<IContainerBuilder> extraArgs = default, IProgress<float> progress = default);
        public UniTask UnloadSceneAsync(string sceneName);
    }
}
