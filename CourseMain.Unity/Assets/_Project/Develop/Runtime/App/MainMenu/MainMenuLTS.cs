using _Project.Develop.Runtime.App.UI.MainMenu;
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
            builder.Register<ISceneBootstrap, MainMenuBootstrap>(Lifetime.Singleton);

            //ui
            builder.Register<MainMenuPresenter>(Lifetime.Singleton);
            builder.Register<MainMenuCoordinator>(Lifetime.Singleton);
        }
    }
}
