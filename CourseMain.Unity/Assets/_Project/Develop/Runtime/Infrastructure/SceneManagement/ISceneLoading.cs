using Cysharp.Threading.Tasks;
using System;
using System.Threading;

namespace _Project.Develop.Runtime.Infrastructure.SceneManagement
{
    public interface ISceneLoading
    {
        public UniTask LoadAsync(string sceneName, CancellationToken cancelToken, IProgress<float> progress = default);
    }
}
