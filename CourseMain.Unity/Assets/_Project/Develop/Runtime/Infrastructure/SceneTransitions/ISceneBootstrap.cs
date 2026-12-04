using Cysharp.Threading.Tasks;
using System;
using System.Threading;

namespace _Project.Develop.Runtime.Infrastructure.SceneTransitions
{
    public interface ISceneBootstrap
    {
        public UniTask InitializeAsync(CancellationToken cancelToken, IProgress<float> progress = null);
        public void Boot();
    }
}
