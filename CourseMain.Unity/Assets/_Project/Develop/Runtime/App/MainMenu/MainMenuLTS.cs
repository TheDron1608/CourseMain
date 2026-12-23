using _Project.Develop.Runtime.App.UI.MainMenu;
using _Project.Develop.Runtime.App.UI.MetaUI;
using _Project.Develop.Runtime.Infrastructure.SceneTransitions;
using Assets._Project.Develop.Runtime.App.MainMenu;
using VContainer;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.MainMenu
{
    public sealed class MainMenuLTS : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            //bootstrap
            builder.Register<ISceneBootstrap, MainMenuBootstrap>(Lifetime.Singleton);

            //ui coordinator
            builder.Register<MainMenuCoordinator>(Lifetime.Singleton);

            //ui presenters
            builder.Register<MainMenuPresenter>(Lifetime.Transient);
            builder.Register<WalletPresenter>(Lifetime.Transient);
            builder.Register<CurrencyPresenter>(Lifetime.Transient);

            //debug
            builder.RegisterEntryPoint<MainMenuDebugInput>(Lifetime.Singleton);
        }
    }
}
