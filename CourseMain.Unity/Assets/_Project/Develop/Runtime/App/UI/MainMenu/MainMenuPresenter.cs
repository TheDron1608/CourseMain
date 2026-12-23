using _Project.Develop.Runtime.App.Meta.Economy;
using _Project.Develop.Runtime.App.Meta.Progress;
using _Project.Develop.Runtime.App.Navigation;
using _Project.Develop.Runtime.App.UI.MetaUI;
using _Project.Develop.Runtime.Infrastructure.UI.Presenters;
using _Project.Develop.Runtime.Infrastructure.UI.ViewManagement;
using Cysharp.Threading.Tasks;
using System.Threading;

namespace _Project.Develop.Runtime.App.UI.MainMenu
{
    public sealed class MainMenuPresenter : AbstractPresenter<MainMenuView>
    {
        private GameNavigator _navigator;
        private LevelProgressManager _levelProgress;
        private IPresenterFactory _presenterFactory;

        public MainMenuPresenter(IViewFactory factory, GameNavigator naviagor, LevelProgressManager levelProgress, IPresenterFactory presenterFactory) : base(factory)
        {
            _navigator = naviagor;
            _levelProgress = levelProgress;
            _presenterFactory = presenterFactory;
        }

        protected override void OnInitialize()
        {
            AddChildPresenter(_presenterFactory.Create<WalletView, WalletPresenter>(View.Wallet));
        }

        protected override UniTask InitializeInternalAsync(CancellationToken cancelToken)
        {
            View.StartButton.OnClick += StartButton_OnClick;
            return UniTask.CompletedTask;
        }

        protected override UniTask ShowInternalAsync(CancellationToken cancelToken)
        {
            View.SetInteractable(true);
            return UniTask.CompletedTask;
        }

        protected override void DisposeInternal()
        {
            View.StartButton.OnClick -= StartButton_OnClick;
        }

        private void StartButton_OnClick()
        {
            View.SetInteractable(false);
            _navigator.LoadGameplay(new(_levelProgress.CurrentLevel.Value));
        }
    }
}
