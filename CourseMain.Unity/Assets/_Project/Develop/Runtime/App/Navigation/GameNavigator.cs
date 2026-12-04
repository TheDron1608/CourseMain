using _Project.Develop.Runtime.App.Gameplay;
using _Project.Develop.Runtime.Infrastructure.ConfigLoading;
using _Project.Develop.Runtime.Infrastructure.Progress;
using _Project.Develop.Runtime.Infrastructure.SceneManagement;
using _Project.Develop.Runtime.Infrastructure.SceneTransitions;
using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer;

namespace _Project.Develop.Runtime.App.Navigation
{
    public sealed class GameNavigator
    {
        private SceneTransitionService _sceneTransitionService;
        private ConfigProvider _config;
        private GameNavtigationConfig _navConfig;
        private ILabelableProgress<float> _progress;

        public GameNavigator(SceneTransitionService sceneTransitionService, ConfigProvider config, ILabelableProgress<float> progress)
        {
            _sceneTransitionService = sceneTransitionService;
            _config = config;
            _progress = progress;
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
            _sceneTransitionService.ChangeMainSceneAsync(name, Application.exitCancellationToken, progress: _progress).Forget();
        }

        private void ChangeScene<T>(string name, T extraArgs) where T : ISceneArgs
        {
            _sceneTransitionService.ChangeMainSceneAsync(name, Application.exitCancellationToken, e => e.RegisterInstance(extraArgs), progress: _progress).Forget();
        }
    }
}
