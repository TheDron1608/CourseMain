using System;
using UnityEngine;

namespace _Project.Develop.Runtime.Infrastructure.ApplicationStatus
{
    public sealed class ApplicationStatusNotifier : MonoBehaviour, IApplicationStatusNotifier
    {
        public event Action<bool> ApplicationPause;
        public event Action<bool> ApplicationFocus;
        public event Action ApplicationQuit;

        private void OnApplicationPause(bool pause)
        {
            ApplicationPause?.Invoke(pause);
        }

        private void OnApplicationFocus(bool focus)
        {
            ApplicationFocus?.Invoke(focus);
        }

        private void OnApplicationQuit()
        {
            ApplicationQuit?.Invoke();
        }
    }
}
