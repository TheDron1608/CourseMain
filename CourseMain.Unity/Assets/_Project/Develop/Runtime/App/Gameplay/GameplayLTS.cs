using _Project.Develop.Runtime.Infrastructure.SceneTransitions;
using VContainer;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.Gameplay
{
    public sealed class GameplayLTS : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<ISceneBootstrap, GameplayBootstrap>(Lifetime.Singleton);
            builder.RegisterEntryPoint<GameplayDebugInput>();
        }
    }
}
