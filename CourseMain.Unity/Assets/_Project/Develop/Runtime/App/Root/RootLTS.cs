using _Project.Develop.Runtime.App.Meta.Economy;
using _Project.Develop.Runtime.App.Meta.Progress;
using _Project.Develop.Runtime.App.Navigation;
using _Project.Develop.Runtime.Infrastructure.ApplicationStatus;
using _Project.Develop.Runtime.Infrastructure.ConfigLoading;
using _Project.Develop.Runtime.Infrastructure.Progress;
using _Project.Develop.Runtime.Infrastructure.SceneManagement;
using _Project.Develop.Runtime.Infrastructure.SceneTransitions;
using _Project.Infrastructure.Assets._Project.Develop.Runtime.Infrastructure.Progress;
using System.Collections.Generic;
using VContainer;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.Root
{
    public class RootLTS : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            //scene management
            builder.Register<ISceneLoading, BuiltInSceneLoading>(Lifetime.Singleton);
            builder.Register<GameNavigator>(Lifetime.Singleton);
            builder.Register<ConfigProvider>(Lifetime.Singleton)
                .WithParameter<IEnumerable<IConfigLoader>>(new List<IConfigLoader>()
                {
                    new ResourceConfigLoader(typeof(GameNavtigationConfig), "Configs/GameNavigationConfig")
                });
            builder.Register<SceneService>(Lifetime.Singleton);
            builder.Register<SceneTransitionService>(Lifetime.Singleton);

            //meta
            builder.Register<WalletManager>(Lifetime.Singleton);
            builder.Register<LevelProgressManager>(Lifetime.Singleton);

            //application status
            builder.RegisterComponentOnNewGameObject<ApplicationStatusNotifier>(Lifetime.Singleton)
                .DontDestroyOnLoad()
                .As<IApplicationStatusNotifier>();

            //logging
            builder.Register<ILabelableProgress<float>, LogProgress>(Lifetime.Transient);
        }
    }
}
