using UnityEngine;
using VContainer.Unity;

namespace Assets._Project.Develop.Runtime.App.Bootstrap
{
    internal sealed class AppBootstrap : IStartable
    {
        const int TARGET_FREAMERATE = 60;

        public void Start()
        {
            SetupApp();

            Debug.Log("Game boot success");
        }

        private void SetupApp()
        {
            Application.targetFrameRate = TARGET_FREAMERATE;
            QualitySettings.vSyncCount = 0;
        }
    }
}
