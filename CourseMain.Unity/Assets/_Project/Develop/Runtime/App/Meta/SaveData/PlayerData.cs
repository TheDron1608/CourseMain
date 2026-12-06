using _Project.Develop.Runtime.App.Meta.Economy;
using _Project.Develop.Runtime.App.Meta.Progress;
using _Project.Develop.Runtime.Infrastructure.DataManagement;

namespace _Project.Develop.Runtime.App.Meta.SaveData
{
    public struct PlayerData : ISaveData
    {
        public WalletData Wallet;
        public ProgressData Progress;

        public string GetSaveKey() => "PlayerData";
    }
}
