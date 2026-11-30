using _Project.Develop.Runtime.Infrastructure.SceneManagement;

namespace _Project.Develop.Runtime.App.Gameplay
{
    public sealed class GameplaySceneArgs : ISceneArgs
    {
        public int Level { get; }

        public GameplaySceneArgs(int level) 
        { 
            Level = level; 
        }
    }
}
