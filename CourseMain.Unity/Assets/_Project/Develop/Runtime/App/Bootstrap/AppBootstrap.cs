using _Project.Develop.Runtime.App.Meta.SaveData;
using _Project.Develop.Runtime.App.Navigation;
using _Project.Develop.Runtime.App.UI.ScreenLoading;
using _Project.Develop.Runtime.Infrastructure.ConfigLoading;
using _Project.Develop.Runtime.Infrastructure.Progress;
using _Project.Infrastructure.Assets._Project.Develop.Runtime.Infrastructure.DataManagement.DataProviders;
using Codice.Utils;
using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;
using UnityEngine.InputSystem.UI;
using VContainer;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.Bootstrap
{
    public sealed class AppBootstrap : IAsyncStartable
    {
        const int TARGET_FREAMERATE = 60;

        private readonly GameNavigator _navigator;
        private readonly ConfigProvider _config;
        private readonly DataProvider<PlayerData> _playerData;
        private readonly LoadingScreenCoordinator _loadingCoordinator;

        public AppBootstrap(
            IObjectResolver resolver,
            GameNavigator navigator,
            ConfigProvider config,
            DataProvider<PlayerData> playerData,
            LoadingScreenCoordinator loadingCoordinator,
            InputSystemUIInputModule uiInput,
            LoadingScreenPresenter loadingPresenter
            )
        {
            _navigator = navigator;
            _config = config;
            _playerData = playerData;
            _loadingCoordinator = loadingCoordinator;
        }

        public async UniTask StartAsync(CancellationToken cancelToken = default)
        {
            SetupApp();

            try
            {
                await _loadingCoordinator.InitializeAllAsync(cancelToken);
                await _config.LoadAsync(cancelToken);
                await _playerData.LoadAsync(cancelToken);
            }
            catch (OperationCanceledException)
            {
                Application.Quit();
            }

            Debug.Log("boot successfully");

            _navigator.LoadMainMenu();
        }

        private void SetupApp()
        {
            Application.targetFrameRate = TARGET_FREAMERATE;
            QualitySettings.vSyncCount = 0;
        }
    }
}
