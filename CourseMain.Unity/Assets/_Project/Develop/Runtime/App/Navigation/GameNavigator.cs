using _Project.Develop.Runtime.Infrastructure.SceneManagement;

namespace _Project.Develop.Runtime.App.Navigation
{
    public sealed class GameNavigator
    {
        const string GAMEPLAY_SCENE = "Gameplay";
        const string MAIN_MENU_SCENE = "MainMenu";

        private ISceneLoading _sceneLoading;

        public GameNavigator(ISceneLoading sceneLoading)
        {
            _sceneLoading = sceneLoading;
        }

        public void LoadGameplay() => _sceneLoading.Load(GAMEPLAY_SCENE);
        public void LoadMainMenu() => _sceneLoading.Load(MAIN_MENU_SCENE);
    }
}
