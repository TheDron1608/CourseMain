using _Project.Develop.Runtime.App.Navigation;
using UnityEngine.InputSystem;
using VContainer.Unity;

namespace Assets._Project.Develop.Runtime.App.MainMenu
{
    public sealed class MainMenuDebugInput : ITickable
    {
        private GameNavigator _navigator;

        public MainMenuDebugInput(GameNavigator navigator)
        {
            _navigator = navigator;
        }

        public void Tick()
        {
            if (Keyboard.current?.escapeKey.wasPressedThisFrame ?? false)
            {
                _navigator.LoadGameplay();
            }
        }
    }
}
