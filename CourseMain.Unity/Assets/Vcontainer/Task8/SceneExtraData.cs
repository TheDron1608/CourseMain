using UnityEngine;

namespace Demos.ScopeStacking
{
    internal class SceneExtraData
    {
        public int SceneIndex { get; private set; } = -1;

        public SceneExtraData(int sceneIndex)
        {
            Debug.Log("created new");
            SceneIndex = sceneIndex;
        }
    }
}
