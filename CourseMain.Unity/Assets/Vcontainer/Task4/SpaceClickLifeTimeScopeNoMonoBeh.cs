using VContainer;
using VContainer.Unity;

namespace Demos.LifeCycle
{
    internal class SpaceClickLifeTimeScopeNoMonoBeh : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<IButtonInput, SpaceInput>(Lifetime.Singleton);
            builder.Register<IButtonInput, ShiftInput>(Lifetime.Singleton);
            builder.RegisterEntryPoint<SpaceInputClickLogger>(Lifetime.Singleton);
        }
    }
}
