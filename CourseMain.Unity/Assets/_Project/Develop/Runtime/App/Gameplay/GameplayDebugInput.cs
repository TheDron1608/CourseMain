using _Project.Develop.Runtime.App.Meta.SaveData;
using _Project.Develop.Runtime.App.Navigation;
using _Project.Develop.Runtime.Infrastructure.DataManagement;
using _Project.Infrastructure.Assets._Project.Develop.Runtime.Infrastructure.DataManagement.DataProviders;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.Gameplay
{
    public sealed class GameplayDebugInput : ITickable, IStartable
    {
        private GameNavigator _navigator;
        private GameplaySceneArgs _args;
        private DataProvider<PlayerData> _playerData;

        public GameplayDebugInput(GameNavigator navigator, GameplaySceneArgs args, DataProvider<PlayerData> playerData)
        {
            _navigator = navigator;
            _args = args;
            _playerData = playerData;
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

            if (Keyboard.current.sKey.wasPressedThisFrame)
            {
                _playerData.SaveAsync().Forget();
                Debug.Log("saved");
            }
        }
    }
}
