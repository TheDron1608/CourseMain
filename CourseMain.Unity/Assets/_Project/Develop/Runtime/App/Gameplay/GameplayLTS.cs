using VContainer;
using VContainer.Unity;

namespace Assets._Project.Develop.Runtime.App.Gameplay
{
    internal sealed class GameplayLTS : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterEntryPoint<GameplayBootstrap>();
        }
    }
}
