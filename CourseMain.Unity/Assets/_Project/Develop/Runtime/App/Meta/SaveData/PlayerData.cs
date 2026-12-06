using _Project.Develop.Runtime.App.Meta.Economy;
using _Project.Develop.Runtime.App.Meta.Progress;
using _Project.Develop.Runtime.Infrastructure.DataManagement;

namespace _Project.Develop.Runtime.App.Meta.SaveData
{
    [SavableData("PlayerData")]
    public struct PlayerData
    {
        public WalletData Wallet;
        public ProgressData Progress;
    }
}
