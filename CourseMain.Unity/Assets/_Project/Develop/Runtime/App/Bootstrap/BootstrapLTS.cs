using VContainer;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.Bootstrap
{
    public sealed class BootstrapLTS : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterEntryPoint<AppBootstrap>();
        }
    }
}
