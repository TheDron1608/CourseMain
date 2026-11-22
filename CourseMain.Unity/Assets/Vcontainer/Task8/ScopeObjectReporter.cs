using UnityEngine;
using UnityEngine.SceneManagement;
using VContainer.Unity;

namespace Demos.ScopeStacking
{
    public class ScopeObjectReporter : IInitializable
    {
        private ScopeObject _sobject;
        private string _createdAtSceneName;

        public ScopeObjectReporter(string createdAtSceneName, ScopeObject sobject)
        {
            _sobject = sobject;
            _createdAtSceneName = createdAtSceneName;
        }

        public void Initialize()
        {
            Debug.Log(_createdAtSceneName + " : " + _sobject.Index.ToString());
        }
    }
}