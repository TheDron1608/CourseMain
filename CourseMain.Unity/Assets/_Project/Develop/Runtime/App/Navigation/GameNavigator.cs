using _Project.Develop.Runtime.Infrastructure.ConfigLoading;
using _Project.Develop.Runtime.Infrastructure.SceneManagement;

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

        public void LoadGameplay() => _sceneLoading.Load(NavConfig.GameplaySceneName);
        public void LoadMainMenu() => _sceneLoading.Load(NavConfig.MainMenuSceneName);
    }
}
