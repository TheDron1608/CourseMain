using Unity.Mathematics;

namespace _Project.Develop.Runtime.App.Meta.Progress
{
    public sealed class LevelProgressManager
    {
        public int CurrentLevel { get; private set; } = 1;

        public void FinishLevel(int level)
        {
            CurrentLevel = math.max(level + 1, CurrentLevel);
        }
    }
}
