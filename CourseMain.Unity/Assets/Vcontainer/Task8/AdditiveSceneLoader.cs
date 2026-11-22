using UnityEngine;
using UnityEngine.SceneManagement;
using VContainer.Unity;

namespace Demos.ScopeStacking
{
    public class AdditiveSceneLoader : IInitializable
    {
        const string SCENE_NAME = "AdditiveScene";

        public void Initialize()
        {
            SceneManager.LoadSceneAsync(SCENE_NAME, LoadSceneMode.Additive);
        }
    }
}