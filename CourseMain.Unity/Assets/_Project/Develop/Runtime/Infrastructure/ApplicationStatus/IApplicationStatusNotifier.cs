using System;
using UnityEngine;

namespace _Project.Develop.Runtime.Infrastructure.ApplicationStatus
{
    public interface IApplicationStatusNotifier
    {
        public event Action<bool> ApplicationPause;
        public event Action<bool> ApplicationFocus;
        public event Action ApplicationQuit;
    }
}
