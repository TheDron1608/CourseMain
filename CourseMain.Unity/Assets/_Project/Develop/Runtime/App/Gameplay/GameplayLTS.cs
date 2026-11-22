using VContainer;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.Gameplay
{
    public sealed class GameplayLTS : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterEntryPoint<GameplayBootstrap>();
            builder.RegisterEntryPoint<GameplayDebugInput>();
        }
    }
}
