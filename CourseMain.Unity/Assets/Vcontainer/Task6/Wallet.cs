 using UnityEngine;

namespace Demo.ExtMonoBeh
{
    internal sealed class Wallet
    {
        public int Coins { get; private set; }

        public Wallet(int coins)
        {
            Coins = coins;
        }

        public void AddCoins(int coins)
        {
            Coins += coins;
        }
    }
}
