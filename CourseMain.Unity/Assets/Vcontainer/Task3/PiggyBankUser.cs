using UnityEngine;

namespace VContainer.Disposing
{
    internal sealed class PiggyBankUser
    {
        private readonly PiggyBank _piggyBank;

        public PiggyBankUser(PiggyBank piggyBank)
        {
            _piggyBank = piggyBank;
        }

        public void Collect()
        {
            _piggyBank.InsertCoin(5);

            Debug.Log("added coins");
        }
    }
}
