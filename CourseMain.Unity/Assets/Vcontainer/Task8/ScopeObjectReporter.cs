using UnityEngine;
using UnityEngine.SceneManagement;
using VContainer.Unity;

namespace Demos.ScopeStacking
{
    internal class ScopeObjectReporter : IInitializable
    {
        private ScopeObject _sobject;
        private SceneExtraData _extraData;
        private string _createdAtSceneName;

        public ScopeObjectReporter(string createdAtSceneName, ScopeObject sobject, SceneExtraData extraData)
        {
            _sobject = sobject;
            _extraData = extraData;
            _createdAtSceneName = createdAtSceneName;
        }

        public void Initialize()
        {
            Debug.Log(_createdAtSceneName + " : " + _extraData.SceneIndex.ToString() + " : " + _sobject.Index.ToString());
        }
    }
}