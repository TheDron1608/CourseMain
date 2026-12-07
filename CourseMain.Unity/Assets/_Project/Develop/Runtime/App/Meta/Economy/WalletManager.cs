using _Project.Develop.Runtime.App.Meta.SaveData;
using _Project.Develop.Runtime.Infrastructure.DataManagement.DataProviders;
using UnityEngine;

namespace _Project.Develop.Runtime.App.Meta.Economy
{
    public sealed class WalletManager : IDataHandler<PlayerData>
    {
        private WalletData _wallet;

        public int GetBallance(CurrencyId currency)
        {
            return _wallet.Ballance[currency];
        }

        public void AddMoney(CurrencyId currency, int amount)
        {
            if (_wallet.Ballance.ContainsKey(currency))
            {
                _wallet.Ballance[currency] += amount;
            }
            else
            {
                _wallet.Ballance[currency] = amount;
            }
        }

        public bool TrySpendMoney(CurrencyId currency, int price)
        {
            if (_wallet.Ballance.TryGetValue(currency, out int currencyAmount) && currencyAmount < price) return false;

            _wallet.Ballance[currency] -= price;
            return true;
        }

        public void ReadFrom(PlayerData? obj)
        {
            _wallet = obj?.Wallet ?? new();

            ValidateWalletBallance(ref _wallet);
        }

        private void ValidateWalletBallance(ref WalletData wallet)
        {
            if (wallet.Ballance == null) wallet.Ballance = new();

            foreach (CurrencyId enumVal in typeof(CurrencyId).GetEnumValues())
            {
                if (!wallet.Ballance.ContainsKey(enumVal) || wallet.Ballance[enumVal] < 0)
                {
                    wallet.Ballance[enumVal] = 0;
                }
            }
        }

        public void WriteTo(ref PlayerData obj)
        {
            obj.Wallet = _wallet;
        }
    }
}
