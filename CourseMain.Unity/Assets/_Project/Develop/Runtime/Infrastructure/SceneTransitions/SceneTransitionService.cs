using _Project.Develop.Runtime.Infrastructure.Progress;
using _Project.Develop.Runtime.Infrastructure.SceneManagement;
using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;
using VContainer;
using VContainer.Unity;

namespace _Project.Develop.Runtime.Infrastructure.SceneTransitions
{
    public sealed class SceneTransitionService
    {
        private SceneService _sceneService;
        private bool _isInSceneTransition = false;
        private ISceneLoadingCoordinator _loadingCoordinator;

        public SceneTransitionService(SceneService sceneService, ISceneLoadingCoordinator loadingCoordinator)
        {
            _sceneService = sceneService;
            _loadingCoordinator = loadingCoordinator;
        }

        public async UniTask ChangeMainSceneAsync(string sceneName, CancellationToken cancelToken, Action<VContainer.IContainerBuilder> extraArgs = null)
        {
            if (_isInSceneTransition)
            {
                Debug.LogWarning("scene change failed: another scene is loading");
            }
            _isInSceneTransition = true;

            ISceneBootstrap newBootstrap = null;

            try
            {
                LoadingProgress newSceneLoadingProgress = new();

                await _loadingCoordinator.ShowLoadingScreenAsync(newSceneLoadingProgress, cancelToken);

                Scene newScene = await _sceneService.ChangeMainSceneAsync(sceneName, cancelToken, extraArgs, newSceneLoadingProgress);

                newBootstrap = LifetimeScope.Find<LifetimeScope>(newScene)?.Container?.Resolve<ISceneBootstrap>()
                    ?? throw new InvalidOperationException("not found life time scope or scene bootstrap for scene: " + newScene.name);

                await newBootstrap.InitializeAsync(cancelToken, progress: newSceneLoadingProgress);

                newBootstrap.Boot();

            }
            finally
            {
                await _loadingCoordinator.HideLoadingScreenAsync(cancelToken);
                _isInSceneTransition = false;
            }

        }
    }
}
