using Cysharp.Threading.Tasks;
using System.Threading;

namespace _Project.Develop.Runtime.Infrastructure.SceneTransitions
{
    public interface ISceneBootstrap
    {
        public UniTask InitializeAsync(CancellationToken cancelToken);
        public void Boot();
    }
}
