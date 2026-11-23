using _Project.Develop.Runtime.App.Navigation;
using _Project.Develop.Runtime.Infrastructure.ConfigLoading;
using _Project.Develop.Runtime.Infrastructure.SceneManagement;
using System.Collections.Generic;
using VContainer;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.Root
{
    public class RootLTS : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<ISceneLoading, BuiltInSceneLoading>(Lifetime.Singleton);
            builder.Register<GameNavigator>(Lifetime.Singleton);
            builder.Register<ConfigProvider>(Lifetime.Singleton)
                .WithParameter<IEnumerable<IConfigLoader>>(new List<IConfigLoader>()
                {
                    new ResourceConfigLoader(typeof(GameNavtigationConfig), "Configs/GameNavigationConfig")
                });
        }
    }
}
