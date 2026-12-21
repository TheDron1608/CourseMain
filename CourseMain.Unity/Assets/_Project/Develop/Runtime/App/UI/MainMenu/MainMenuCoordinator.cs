using _Project.Develop.Runtime.Infrastructure.UI.Coordinators;
using _Project.Develop.Runtime.Infrastructure.UI.Presenters;
using _Project.Develop.Runtime.Infrastructure.UI.ViewManagement;
using Cysharp.Threading.Tasks;
using System;
using System.Threading;

namespace _Project.Develop.Runtime.App.UI.MainMenu
{
    public class MainMenuCoordinator : ICoordinator
    {
        const string MAIN_MENU_VIEW_PATH = "UI/MainMenuView";

        private MainMenuPresenter _mainMenuPresenter;
        private IViewFactory _viewFactory;
        private IPresenterFactory _presenterFactory;
        private UIRoot _uiRoot;

        private CancellationTokenSource _hideAllCancelTokenSrc = new();

        public MainMenuCoordinator(IViewFactory viewFactory, IPresenterFactory presenterFactory, UIRoot uiRoot)
        {
            _viewFactory = viewFactory;
            _uiRoot = uiRoot;
            _presenterFactory = presenterFactory;
        }

        public async UniTask InitializeAllAsync(CancellationToken cancelToken, IProgress<float> progress = null)
        {
            MainMenuView mainMenuView = await _viewFactory.CreateAsync<MainMenuView>(MAIN_MENU_VIEW_PATH, _uiRoot.HUDLayer, cancelToken);
            _mainMenuPresenter = _presenterFactory.Create<MainMenuView, MainMenuPresenter>(mainMenuView);
            await _mainMenuPresenter.InitializeAsync(cancelToken, progress);
        }

        public void StartMainMenu()
        {
            _mainMenuPresenter.ShowAsync(_hideAllCancelTokenSrc.Token).Forget();
        }

        public void Dispose()
        {
            _hideAllCancelTokenSrc.Cancel();
        }
    }
}
