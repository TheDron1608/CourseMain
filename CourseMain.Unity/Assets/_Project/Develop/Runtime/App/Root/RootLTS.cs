using _Project.Develop.Runtime.App.Meta.Economy;
using _Project.Develop.Runtime.App.Meta.Progress;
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
            //Scene management
            builder.Register<ISceneLoading, BuiltInSceneLoading>(Lifetime.Singleton);
            builder.Register<GameNavigator>(Lifetime.Singleton);
            builder.Register<ConfigProvider>(Lifetime.Singleton)
                .WithParameter<IEnumerable<IConfigLoader>>(new List<IConfigLoader>()
                {
                    new ResourceConfigLoader(typeof(GameNavtigationConfig), "Configs/GameNavigationConfig")
                });

            //meta
            builder.Register<WalletManager>(Lifetime.Singleton);
            builder.Register<LevelProgressManager>(Lifetime.Singleton);
        }
    }
}
