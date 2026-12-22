using _Project.Develop.Runtime.App.Meta.SaveData;
using _Project.Develop.Runtime.Infrastructure.DataManagement.DataProviders;
using _Project.Develop.Runtime.Infrastructure.Utils.ReactiveProps;
using Unity.Mathematics;

namespace _Project.Develop.Runtime.App.Meta.Progress
{
    public sealed class LevelProgressManager : IDataHandler<PlayerData>
    {
        const int DEFAULT_LEVEL = 1;

        private ReactiveProp<int> _currentLevel = new(DEFAULT_LEVEL);
        public IReadOnlyReactiveProp<int> CurrentLevel => _currentLevel;

        public void FinishLevel(int level)
        {
            _currentLevel.Value = math.max(level + 1, CurrentLevel.Value);
        }

        public void ReadFrom(PlayerData? obj)
        {
            _currentLevel.Value = obj?.Progress.Level ?? DEFAULT_LEVEL;
        }

        public void WriteTo(ref PlayerData obj)
        {
            obj.Progress.Level = _currentLevel.Value;
        }
    }
}
