using _Project.Develop.Runtime.Infrastructure.SceneTransitions;
using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.Gameplay
{
    public sealed class GameplayBootstrap : ISceneBootstrap
    {
        public void Boot()
        {
            
        }

        public async UniTask InitializeAsync(CancellationToken cancelToken)
        {
            await UniTask.Delay(TimeSpan.FromSeconds(3));
        }
    }
}
