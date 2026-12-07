using _Project.Develop.Runtime.App.Meta.SaveData;
using _Project.Develop.Runtime.App.Navigation;
using _Project.Develop.Runtime.Infrastructure.ConfigLoading;
using _Project.Develop.Runtime.Infrastructure.DataManagement.DataProviders;
using _Project.Develop.Runtime.Infrastructure.Progress;
using _Project.Infrastructure.Assets._Project.Develop.Runtime.Infrastructure.DataManagement.DataProviders;
using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.Bootstrap
{
    public sealed class AppBootstrap : IAsyncStartable
    {
        const int TARGET_FREAMERATE = 60;

        private GameNavigator _navigator;
        private ConfigProvider _config;
        private ILabelableProgress<float> _progress;
        private DataProvider<PlayerData> _playerData;

        public AppBootstrap(GameNavigator navigator, ConfigProvider config, ILabelableProgress<float> progress, DataProvider<PlayerData> playerData)
        {
            _navigator = navigator;
            _config = config;
            _progress = progress;
            _playerData = playerData;
        }

        public async UniTask StartAsync(CancellationToken cancelToken = default)
        {
            SetupApp();
            try
            {
                await _config.LoadAsync(cancelToken, _progress);
                await _playerData.LoadAsync(cancelToken, _progress);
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
