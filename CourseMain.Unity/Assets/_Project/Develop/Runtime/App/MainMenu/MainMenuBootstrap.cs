using _Project.Develop.Runtime.Infrastructure.SceneTransitions;
using Cysharp.Threading.Tasks;
using System;
using System.Threading;

namespace Assets._Project.Develop.Runtime.App.MainMenu
{
    public class MainMenuBootstrap : ISceneBootstrap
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
