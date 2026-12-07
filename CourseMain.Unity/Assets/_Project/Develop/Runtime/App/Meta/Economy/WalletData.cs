using System.Collections.Generic;

namespace _Project.Develop.Runtime.App.Meta.Economy
{
    public struct WalletData
    {
        public WalletData(Dictionary<CurrencyId, int> ballance)
        {
            Ballance = ballance;

            foreach (CurrencyId enumVal in typeof(CurrencyId).GetEnumValues())
            {
                if (!Ballance.ContainsKey(enumVal) || Ballance[enumVal] < 0)
                {
                    Ballance[enumVal] = 0;
                }
            }
        }

        public Dictionary<CurrencyId, int> Ballance;
    }
}
