using _Project.Develop.Runtime.App.Meta.SaveData;
using _Project.Develop.Runtime.Infrastructure.DataManagement.DataProviders;
using Unity.Mathematics;

namespace _Project.Develop.Runtime.App.Meta.Progress
{
    public sealed class LevelProgressManager : IDataHandler<PlayerData>
    {
        const int DEFAULT_LEVEL = 1;

        public int CurrentLevel { get; private set; } = DEFAULT_LEVEL;

        public void FinishLevel(int level)
        {
            CurrentLevel = math.max(level + 1, CurrentLevel);
        }

        public void ReadFrom(PlayerData? obj)
        {
            CurrentLevel = obj?.Progress.Level ?? DEFAULT_LEVEL;
        }

        public void WriteTo(PlayerData? obj)
        {
            throw new System.NotImplementedException();
        }
    }
}
