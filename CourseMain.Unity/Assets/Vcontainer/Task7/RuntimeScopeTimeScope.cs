using VContainer;
using VContainer.Unity;

namespace Demos.RuntimeScope
{
    internal sealed class RuntimeScopeTimeScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<IButtonInput, SpaceInput>(Lifetime.Singleton);
            builder.Register<CubeFactory>(Lifetime.Singleton);
            builder.RegisterEntryPoint<CubeSpawner>(Lifetime.Singleton);
        }
    }
}
