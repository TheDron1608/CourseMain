using _Project.Develop.Runtime.App.Meta.SaveData;
using _Project.Develop.Runtime.App.Navigation;
using _Project.Develop.Runtime.App.UI.Global;
using _Project.Develop.Runtime.Infrastructure.ConfigLoading;
using _Project.Develop.Runtime.Infrastructure.DataManagement.DataProviders;
using _Project.Develop.Runtime.Infrastructure.Progress;
using _Project.Infrastructure.Assets._Project.Develop.Runtime.Infrastructure.DataManagement.DataProviders;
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

        private readonly IObjectResolver _resolver;
        private readonly GameNavigator _navigator;
        private readonly ConfigProvider _config;
        private readonly ILabelableProgress<float> _progress;
        private readonly DataProvider<PlayerData> _playerData;
        private readonly GlobalCoordinator _globalCoordinator;
        private readonly InputSystemUIInputModule _uiInput;

        public AppBootstrap(
            IObjectResolver resolver,
            GameNavigator navigator, 
            ConfigProvider config, 
            DataProvider<PlayerData> playerData, 
            GlobalCoordinator globalCoordinator, 
            InputSystemUIInputModule uiInput,
            ILabelableProgress<float> progress
            )
        {
            _resolver = resolver;
            _navigator = navigator;
            _config = config;
            _playerData = playerData;
            _globalCoordinator = globalCoordinator;
            _uiInput = uiInput;
            _progress = progress;
        }

        public async UniTask StartAsync(CancellationToken cancelToken = default)
        {
            SetupApp();

            _resolver.Instantiate(_uiInput);

            try
            {
                await _config.LoadAsync(cancelToken, _progress);
                await _playerData.LoadAsync(cancelToken, _progress);
            }
            catch (OperationCanceledException)
            {
                Application.Quit();
            }

            await _globalCoordinator.InitializeAllAsync(cancelToken, _progress);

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
