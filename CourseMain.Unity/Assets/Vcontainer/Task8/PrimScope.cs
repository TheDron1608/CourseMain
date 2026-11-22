using VContainer;
using VContainer.Unity;

namespace Demos.ScopeStacking
{
    public class PrimScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<ScopeObject>(Lifetime.Scoped);
            builder.RegisterEntryPoint<ScopeObjectReporter>(Lifetime.Singleton).WithParameter("PrimScene");
            builder.Register<SceneExtraData>(Lifetime.Singleton).WithParameter(42);
            builder.RegisterEntryPoint<AdditiveSceneLoader>(Lifetime.Singleton);
        }
    }
}