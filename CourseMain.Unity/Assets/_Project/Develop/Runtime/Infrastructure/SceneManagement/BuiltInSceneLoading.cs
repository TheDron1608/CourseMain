using System;
using UnityEngine.SceneManagement;

namespace _Project.Develop.Runtime.Infrastructure.SceneManagement
{
    public sealed class BuiltInSceneLoading : ISceneLoading
    {
        public void Load(string sceneKey)
        {
            SceneManager.LoadScene(sceneKey);
        }
    }
}
