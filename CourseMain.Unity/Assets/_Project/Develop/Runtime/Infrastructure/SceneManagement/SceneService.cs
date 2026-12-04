using _Project.Develop.Runtime.Infrastructure.ConfigLoading;
using _Project.Develop.Runtime.Infrastructure.Progress;
using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine.SceneManagement;

namespace _Project.Develop.Runtime.Infrastructure.SceneManagement
{
    public class SceneService
    {
        const string EMPTY_SCENE_NAME = "Empty";

        private ISceneLoading _sceneLoader;
        private List<Scene> _loadedScenes = new();


        public SceneService(ISceneLoading sceneLoader)
        {
            _sceneLoader = sceneLoader;
            _loadedScenes = new List<Scene> { SceneManager.GetActiveScene() };
        }

        public async UniTask<Scene> ChangeMainSceneAsync(string sceneName, CancellationToken cancelToken, Action<VContainer.IContainerBuilder> extraArgs = null, IProgress<float> progress = null)
        {
            await _sceneLoader.LoadAsync(EMPTY_SCENE_NAME, cancelToken, extraArgs);
            cancelToken.ThrowIfCancellationRequested();

            foreach (Scene scene in _loadedScenes) await _sceneLoader.UnloadSceneAsync(scene.name);
            _loadedScenes.Clear();
            cancelToken.ThrowIfCancellationRequested();

            await _sceneLoader.LoadAsync(sceneName, cancelToken, extraArgs, progress);
            await _sceneLoader.UnloadSceneAsync(EMPTY_SCENE_NAME);

            Scene mainScene = SceneManager.GetSceneByName(sceneName);
            _loadedScenes.Add(mainScene);
            return mainScene;
        }
    }
}
