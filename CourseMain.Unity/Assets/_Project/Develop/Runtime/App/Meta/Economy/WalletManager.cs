using _Project.Develop.Runtime.Infrastructure.DataManagement.DataProviders;

namespace _Project.Develop.Runtime.App.Meta.Economy
{
    public sealed class WalletManager : IDataHandler<WalletData>
    {
        private WalletData _wallet;

        public int GetBallance(CurrencyId currency)
        {
            return _wallet.Ballance[currency];
        }

        public void AddMoney(CurrencyId currency, int amount)
        {
            _wallet.Ballance[currency] += amount;
        }

        public bool TrySpendMoney(CurrencyId currency, int price)
        {
            if (_wallet.Ballance[currency] < price) return false;

            _wallet.Ballance[currency] -= price;
            return true;
        }

        public void ReadFrom(WalletData? obj)
        {
            _wallet = obj ?? new();
        }

        public void WriteTo(WalletData? obj)
        {
            obj = _wallet;
        }
    }
}
