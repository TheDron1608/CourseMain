using VContainer;
using VContainer.Unity;

namespace Demos.Registering
{
    internal class SpaceClickLifeTimeScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<IButtonInput, SpaceInput>(Lifetime.Singleton);
            builder.Register<IButtonInput, ShiftInput>(Lifetime.Singleton);
            builder.Register<SpaceInputClickLogger>(Lifetime.Singleton);
        }

        private void Start()
        {
            Container.Resolve<SpaceInputClickLogger>().LogAvaibleInputs();
        }
    }
}
