using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace _Project.Develop.Runtime.Infrastructure.SceneManagement
{
    public class SceneService
    {
        private ISceneLoading _sceneLoader;
        private List<Scene> _loadedScenes = new();


        public SceneService(ISceneLoading sceneLoader)
        {
            _sceneLoader = sceneLoader;
            _loadedScenes = new List<Scene> { SceneManager.GetActiveScene() };
        }

        public async UniTask<Scene> ChangeMainSceneAsync(string sceneName, CancellationToken cancelToken, Action<VContainer.IContainerBuilder> extraArgs = null, IProgress<float> progress = null)
        {
            await _sceneLoader.LoadAsync(sceneName, cancelToken, extraArgs, progress);
            cancelToken.ThrowIfCancellationRequested();

            await UniTask.WhenAll(_loadedScenes.Select(e => _sceneLoader.UnloadSceneAsync(e.name)));
            _loadedScenes.Clear();

            Scene mainScene = SceneManager.GetSceneByName(sceneName);
            _loadedScenes.Add(mainScene);
            return mainScene;
        }
    }
}
