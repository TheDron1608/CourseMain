using VContainer;
using VContainer.Unity;

namespace Demos.ScopeStacking
{
    public class AdditiveScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<ScopeObject>(Lifetime.Scoped);
            builder.RegisterEntryPoint<ScopeObjectReporter>(Lifetime.Singleton).WithParameter("AdditiveScene");
        }
    }
}