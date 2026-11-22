using VContainer;
using VContainer.Unity;

namespace Assets._Project.Develop.Runtime.App.Bootstrap
{
    internal sealed class BootstrapLTS : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterEntryPoint<AppBootstrap>();
        }
    }
}
