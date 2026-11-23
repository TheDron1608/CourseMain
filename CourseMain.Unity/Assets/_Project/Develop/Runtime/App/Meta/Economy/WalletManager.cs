using System;
using System.Collections.Generic;

namespace _Project.Develop.Runtime.App.Meta.Economy
{
    public sealed class WalletManager
    {
        private Dictionary<CurrencyId, int> _ballance = new();

        public WalletManager()
        {
            foreach (CurrencyId currencyId in Enum.GetValues(typeof(CurrencyId)))
            {
                _ballance[currencyId] = 0;
            }
        }

        public int GetBallance(CurrencyId currency)
        {
            return _ballance[currency];
        }

        public void AddMoney(CurrencyId currency, int amount)
        {
            _ballance[currency] += amount;
        }

        public bool TrySpendMoney(CurrencyId currency, int price)
        {
            if (_ballance[currency] < price) return false;

            _ballance[currency] -= price;
            return true;
        }
    }
}
