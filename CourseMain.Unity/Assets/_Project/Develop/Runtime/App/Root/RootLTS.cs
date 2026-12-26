using _Project.Develop.Runtime.App.Meta.Economy;
using _Project.Develop.Runtime.App.Meta.Progress;
using _Project.Develop.Runtime.App.Meta.SaveData;
using _Project.Develop.Runtime.App.Navigation;
using _Project.Develop.Runtime.App.UI.ScreenLoading;
using _Project.Develop.Runtime.Infrastructure.ApplicationStatus;
using _Project.Develop.Runtime.Infrastructure.ConfigLoading;
using _Project.Develop.Runtime.Infrastructure.DataManagement;
using _Project.Develop.Runtime.Infrastructure.DataManagement.Repository;
using _Project.Develop.Runtime.Infrastructure.DataManagement.Serialization;
using _Project.Develop.Runtime.Infrastructure.Progress;
using _Project.Develop.Runtime.Infrastructure.ResourceLoading;
using _Project.Develop.Runtime.Infrastructure.SceneManagement;
using _Project.Develop.Runtime.Infrastructure.SceneTransitions;
using _Project.Develop.Runtime.Infrastructure.UI.Presenters;
using _Project.Develop.Runtime.Infrastructure.UI.ViewManagement;
using _Project.Infrastructure.Assets._Project.Develop.Runtime.Infrastructure.DataManagement.DataProviders;
using Newtonsoft.Json;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.UI;
using VContainer;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.Root
{
    public class RootLTS : LifetimeScope
    {
        [SerializeField] private UIRoot _uiRoot;
        [SerializeField] private GlobalUIRoot _globalUIRoot;
        [SerializeField] private InputSystemUIInputModule _uiInput;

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

            //data management
            builder.Register<ISerializer, JSONSerializer>(Lifetime.Singleton)
                .WithParameter(new JsonSerializerSettings()
                {
                    Formatting = Formatting.Indented,
                });
            builder.Register<IDataRepository, JSONDataRepository>(Lifetime.Singleton);
            builder.Register<SaveManager>(Lifetime.Singleton);
            builder.Register<IResourceLoader, ResourcesLoader>(Lifetime.Singleton);
            //savable data management
            builder.Register<DataProvider<PlayerData>>(Lifetime.Singleton);

            //meta
            builder.Register<WalletManager>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
            builder.Register<LevelProgressManager>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();

            //application status
            builder.RegisterComponentOnNewGameObject<ApplicationStatusNotifier>(Lifetime.Singleton)
                .DontDestroyOnLoad()
                .As<IApplicationStatusNotifier>();

            //UI
            builder.RegisterComponentInNewPrefab(_uiRoot, Lifetime.Scoped);
            builder.Register<IViewFactory, ViewFactory>(Lifetime.Scoped);
            builder.Register<IPresenterFactory, PresenterFactory>(Lifetime.Scoped);
            //global UI
            builder.RegisterComponentInNewPrefab(_globalUIRoot, Lifetime.Singleton).DontDestroyOnLoad();
            builder.RegisterComponentInNewPrefab(_uiInput, Lifetime.Singleton).DontDestroyOnLoad();
            builder.RegisterBuildCallback(e => e.Resolve<InputSystemUIInputModule>());
            //loading UI
            builder.Register<LoadingScreenPresenter>(Lifetime.Singleton);
            builder.Register<LoadingScreenCoordinator>(Lifetime.Singleton).As<ISceneLoadingCoordinator>().AsSelf();
        }
    }
}
