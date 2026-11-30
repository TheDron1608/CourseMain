using _Project.Develop.Runtime.App.Navigation;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.Gameplay
{
    public sealed class GameplayDebugInput : ITickable, IStartable
    {
        private GameNavigator _navigator;
        private GameplaySceneArgs _args;

        public GameplayDebugInput(GameNavigator navigator, GameplaySceneArgs args)
        {
            _navigator = navigator;
            _args = args;
        }

        public void Start()
        {
            Debug.Log("Level: " + _args.Level);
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
