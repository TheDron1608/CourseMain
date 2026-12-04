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

        public SceneTransitionService(SceneService sceneService)
        {
            _sceneService = sceneService;
        }

        public async UniTask ChangeMainSceneAsync(string sceneName, CancellationToken cancelToken, Action<VContainer.IContainerBuilder> extraArgs = null, IProgress<float> progress = null)
        {
            if (_isInSceneTransition)
            {
                Debug.LogWarning("scene change failed: another scene is loading");
            }
            _isInSceneTransition = true;

            ISceneBootstrap newBootstrap = null;

            try
            {
                Scene newScene = await _sceneService.ChangeMainSceneAsync(sceneName, cancelToken, extraArgs, progress);

                newBootstrap = LifetimeScope.Find<LifetimeScope>(newScene)?.Container?.Resolve<ISceneBootstrap>()
                    ?? throw new InvalidOperationException("not found life time scope or scene bootstrap for scene: " + newScene.name);

                await newBootstrap.InitializeAsync(cancelToken, progress: progress);

                newBootstrap.Boot();
            }
            finally
            {
                _isInSceneTransition = false;
            }

        }
    }
}
