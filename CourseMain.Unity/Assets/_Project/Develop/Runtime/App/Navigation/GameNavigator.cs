using _Project.Develop.Runtime.App.Gameplay;
using _Project.Develop.Runtime.Infrastructure.ConfigLoading;
using _Project.Develop.Runtime.Infrastructure.SceneManagement;
using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer;

namespace _Project.Develop.Runtime.App.Navigation
{
    public sealed class GameNavigator
    {
        private ISceneLoading _sceneLoading;
        private ConfigProvider _config;
        private GameNavtigationConfig _navConfig;

        public GameNavigator(ISceneLoading sceneLoading, ConfigProvider config)
        {
            _sceneLoading = sceneLoading;
            _config = config;
        }

        private GameNavtigationConfig NavConfig
        {
            get
            {
                if (_navConfig == null) _navConfig = _config.GetConfig<GameNavtigationConfig>();
                return _navConfig;
            }
        }

        public void LoadGameplay(GameplaySceneArgs args) => ChangeScene(NavConfig.GameplaySceneName, args);
        public void LoadMainMenu() => ChangeScene(NavConfig.MainMenuSceneName);

        private void ChangeScene(string name)
        {
            _sceneLoading.LoadAsync(name, Application.exitCancellationToken).Forget();
        }

        private void ChangeScene<T>(string name, T extraArgs) where T : ISceneArgs
        {
            _sceneLoading.LoadAsync(name, Application.exitCancellationToken, e => e.RegisterInstance(extraArgs)).Forget();
        }
    }
}
