 using UnityEngine;

namespace Demo.Args
{
    internal sealed class Wallet
    {
        public int Coins { get; private set; }

        public Wallet(WalletInfo walletInfo)
        {
            Coins = walletInfo.StartCoins;

            Debug.Log("создан кошелек с монетами: " + Coins);
        }

        public void AddCoints(int coins)
        {
            Coins += coins;
        }
    }
}
