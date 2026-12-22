using _Project.Develop.Runtime.App.Meta.Progress;
using _Project.Develop.Runtime.App.Navigation;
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

        public MainMenuPresenter(IViewFactory factory, GameNavigator naviagor, LevelProgressManager levelProgress) : base(factory)
        {
            _navigator = naviagor;
            _levelProgress = levelProgress;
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
