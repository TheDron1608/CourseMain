using UnityEngine;

namespace VContainer.Disposing
{
    internal sealed class PiggyBankReporter
    {
        private readonly PiggyBank _piggyBank;

        public PiggyBankReporter(PiggyBank piggyBank)
        {
            _piggyBank = piggyBank;
        }

        public void Report()
        {
            Debug.Log($"piggy bank ballance: {_piggyBank.Coins}");
        }
    }
}
