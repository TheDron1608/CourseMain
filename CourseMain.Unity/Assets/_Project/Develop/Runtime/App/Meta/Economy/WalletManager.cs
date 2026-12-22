using _Project.Develop.Runtime.App.Meta.SaveData;
using _Project.Develop.Runtime.Infrastructure.DataManagement.DataProviders;
using _Project.Develop.Runtime.Infrastructure.Utils.ReactiveProps;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace _Project.Develop.Runtime.App.Meta.Economy
{
    public sealed class WalletManager : IDataHandler<PlayerData>
    {
        private Dictionary<CurrencyId, ReactiveProp<int>> _wallet = new();

        public IReadOnlyReactiveProp<int> GetBallance(CurrencyId currency)
        {
            return _wallet[currency];
        }

        public void AddMoney(CurrencyId currency, int amount)
        {
            if (_wallet.ContainsKey(currency))
            {
                _wallet[currency].Value += amount;
            }
            else
            {
                _wallet[currency].Value = amount;
            }
        }

        public bool TrySpendMoney(CurrencyId currency, int price)
        {
            if (_wallet[currency].Value < price) return false;

            _wallet[currency].Value -= price;
            return true;
        }

        public void ReadFrom(PlayerData? obj)
        {
            foreach (CurrencyId key in typeof(CurrencyId).GetEnumValues())
            {
                int value = ValidateBallance(obj?.Wallet.Ballance.GetValueOrDefault(key) ?? 0);

                if (_wallet.ContainsKey(key))
                {
                    _wallet[key].Value = value;
                }
                else
                {
                    _wallet[key] = new(value);
                }
            }
        }

        private int ValidateBallance(int value)
        {
            return math.max(value, 0);
        }

        public void WriteTo(ref PlayerData obj)
        {
            foreach (var currency in _wallet)
            {
                obj.Wallet.Ballance[currency.Key] = currency.Value.Value;
            }
        }
    }
}
