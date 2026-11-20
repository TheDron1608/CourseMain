using UnityEngine;

namespace VContainer.Disposing
{
    internal sealed class PiggyBank
    {
        private static int _createdCount = 0;

        public PiggyBank()
        {
            _createdCount++;
            Debug.Log($"new piggy bank #{_createdCount}");
        }

        public int Coins { get; private set; }

        public void InsertCoin(int amount)
        {
            Coins += amount;
        }
    }
}
