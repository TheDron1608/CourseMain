using VContainer;
using VContainer.Unity;

namespace Demos.ScopeStacking
{
    public class AdditiveScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterEntryPoint<ScopeObjectReporter>(Lifetime.Singleton).WithParameter("AdditiveScene");
        }
    }
}