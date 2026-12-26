using _Project.Develop.Runtime.Infrastructure.Progress;
using Cysharp.Threading.Tasks;
using System.Threading;

namespace _Project.Develop.Runtime.Infrastructure.SceneTransitions
{
    public interface ISceneLoadingCoordinator
    {
        public UniTask ShowLoadingScreenAsync(LoadingProgress trackedProgress, CancellationToken cancelToken);
        public UniTask HideLoadingScreenAsync(CancellationToken cancelToken);
    }
}
