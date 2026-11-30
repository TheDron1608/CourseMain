using _Project.Develop.Runtime.App.Meta.Economy;
using _Project.Develop.Runtime.App.Navigation;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer.Unity;

namespace Assets._Project.Develop.Runtime.App.MainMenu
{
    public sealed class MainMenuDebugInput : ITickable
    {
        private GameNavigator _navigator;
        private WalletManager _wallet;

        public MainMenuDebugInput(GameNavigator navigator, WalletManager wallet)
        {
            _navigator = navigator;
            _wallet = wallet;
        }

        public void Tick()
        {
            if (Keyboard.current == null) return;

            if (Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                _navigator.LoadGameplay(new(1));
            }

            if (Keyboard.current.digit0Key.wasPressedThisFrame)
            {
                _wallet.AddMoney(CurrencyId.GOLD, 50);
                Debug.Log("Added 50g, current money: " + _wallet.GetBallance(CurrencyId.GOLD).ToString());
            }

            if (Keyboard.current.digit1Key.wasPressedThisFrame)
            {
                if (_wallet.TrySpendMoney(CurrencyId.GOLD, 100))
                {
                    Debug.Log("Spent 100g, current money: " + _wallet.GetBallance(CurrencyId.GOLD).ToString());
                }
                else
                {
                    Debug.Log("Not enough gold");
                }
            }
        }
    }
}
