using UnityEngine;
using VContainer.Unity;

namespace Demo.Args
{
    internal sealed class WalletReporter : IStartable
    {
        private Wallet _wallet;

        public WalletReporter(Wallet wallet)
        {
            _wallet = wallet;
        }

        public void Start()
        {
            Debug.Log("монеты в кошельке: " + _wallet.Coins);
        }
    }
}
