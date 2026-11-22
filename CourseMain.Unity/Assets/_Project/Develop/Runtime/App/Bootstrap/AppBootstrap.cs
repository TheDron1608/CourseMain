using _Project.Develop.Runtime.App.Navigation;
using UnityEngine;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.Bootstrap
{
    public sealed class AppBootstrap : IStartable
    {
        const int TARGET_FREAMERATE = 60;

        private GameNavigator _navigator;

        public AppBootstrap(GameNavigator navigator)
        {
            _navigator = navigator;
        }

        public void Start()
        {
            SetupApp();

            Debug.Log("boot successfully");

            _navigator.LoadMainMenu();
        }

        private void SetupApp()
        {
            Application.targetFrameRate = TARGET_FREAMERATE;
            QualitySettings.vSyncCount = 0;
        }
    }
}
