using _Project.Develop.Runtime.App.UI.MainMenu;
using _Project.Develop.Runtime.Infrastructure.SceneTransitions;
using Cysharp.Threading.Tasks;
using System;
using System.Threading;

namespace Assets._Project.Develop.Runtime.App.MainMenu
{
    public class MainMenuBootstrap : ISceneBootstrap
    {
        private MainMenuCoordinator _mainCoordinator;

        public MainMenuBootstrap(MainMenuCoordinator mainCoordinator)
        {
            _mainCoordinator = mainCoordinator;
        }

        public void Boot()
        {
            _mainCoordinator.StartMainMenu();
        }

        public async UniTask InitializeAsync(CancellationToken cancelToken, IProgress<float> progress = null)
        {
            await _mainCoordinator.InitializeAllAsync(cancelToken, progress);
        }
    }
}
