using UnityEngine;
using UnityEngine.InputSystem;
using VContainer;

namespace Demo.ExtMonoBeh
{
    internal sealed class CheatCollecting : MonoBehaviour
    {
        private Wallet _wallet;

        [Inject]
        private void Construct(Wallet wallet)
        {
            _wallet = wallet;
            Debug.Log("inject");
        }

        private void Update()
        {
            if (Keyboard.current?.cKey.wasPressedThisFrame ?? false)
            {
                _wallet.AddCoins(1);
                Debug.Log("added coin to wallet, coins: " + _wallet.Coins);
            }
        }
    }
}
