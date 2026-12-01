using _Project.Develop.Runtime.Infrastructure.SceneManagement;
using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;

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

            try
            {
                await _sceneService.ChangeMainSceneAsync(sceneName, cancelToken, extraArgs, progress);
            }
            finally
            {
                _isInSceneTransition = false;
            }
        }
    }
}
