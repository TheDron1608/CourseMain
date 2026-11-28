using _Project.Develop.Runtime.App.Navigation;
using _Project.Develop.Runtime.Infrastructure.ConfigLoading;
using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.Bootstrap
{
    public sealed class AppBootstrap : IAsyncStartable, ITickable
    {
        const int TARGET_FREAMERATE = 60;

        private GameNavigator _navigator;
        private ConfigProvider _config;

        public AppBootstrap(GameNavigator navigator, ConfigProvider config)
        {
            _navigator = navigator;
            _config = config;
        }

        public async UniTask StartAsync(CancellationToken cancellation = default)
        {
            SetupApp();
            try
            {
                await _config.LoadAsync(cancellation);
            }
            catch (OperationCanceledException)
            {
                Application.Quit();
            }

            Debug.Log("boot successfully");

            _navigator.LoadMainMenu();
        }

        public void Tick()
        {
            Debug.Log((_config.GetTotalLoadProgress() * 100f).ToString("0") + '%');
        }

        private void SetupApp()
        {
            Application.targetFrameRate = TARGET_FREAMERATE;
            QualitySettings.vSyncCount = 0;
        }
    }
}
