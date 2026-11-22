using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using VContainer;
using VContainer.Unity;

namespace Demos.ScopeStacking
{
    internal class AdditiveSceneLoader : IInitializable
    {
        const string SCENE_NAME = "AdditiveScene";

        private SceneExtraData _extraData;

        public AdditiveSceneLoader(SceneExtraData extraData)
        {
            _extraData = extraData;
        }

        public void Initialize()
        {
            IDisposable extraLoadData = LifetimeScope.Enqueue(builder => { builder.RegisterInstance(_extraData); Debug.Log("A"); });
            AsyncOperation sceneLoading = SceneManager.LoadSceneAsync(SCENE_NAME, LoadSceneMode.Additive);

            sceneLoading.completed += e => extraLoadData.Dispose();
        }
    }
}