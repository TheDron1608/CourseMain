using _Project.Develop.Runtime.App.Navigation;
using UnityEngine.InputSystem;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.Gameplay
{
    public sealed class GameplayDebugInput : ITickable
    {
        private GameNavigator _navigator;

        public GameplayDebugInput(GameNavigator navigator)
        {
            _navigator = navigator;
        }

        public void Tick()
        {
            if (Keyboard.current == null) return;

            if (Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                _navigator.LoadMainMenu();
            }
        }
    }
}
