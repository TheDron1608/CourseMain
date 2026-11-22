using Assets._Project.Develop.Runtime.App.MainMenu;
using VContainer;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.MainMenu
{
    public sealed class MainMenuLTS : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterEntryPoint<MainMenuBootstrap>();
            builder.RegisterEntryPoint<MainMenuDebugInput>();
        }
    }
}
