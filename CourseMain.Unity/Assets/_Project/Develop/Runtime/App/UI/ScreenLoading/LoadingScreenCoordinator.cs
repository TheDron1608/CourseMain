using _Project.Develop.Runtime.Infrastructure.Progress;
using _Project.Develop.Runtime.Infrastructure.SceneTransitions;
using _Project.Develop.Runtime.Infrastructure.UI.Coordinators;
using _Project.Develop.Runtime.Infrastructure.UI.Presenters;
using _Project.Develop.Runtime.Infrastructure.UI.ViewManagement;
using Cysharp.Threading.Tasks;
using System;
using System.Threading;

namespace _Project.Develop.Runtime.App.UI.ScreenLoading
{
    public class LoadingScreenCoordinator : ICoordinator, ISceneLoadingCoordinator
    {
        const string LOAD_LABEL = "Initializing loading screen";
        const string LOADING_SCREEN_VIEW_PATH = "UI/LoadingScreenOverlay";


        private readonly IViewFactory _viewFactory;
        private readonly IPresenterFactory _presenterFactory;
        private readonly GlobalUIRoot _globalUIRoot;
        private LoadingScreenPresenter _loadingScreenPresenter;

        public LoadingScreenCoordinator(IViewFactory viewFactory, IPresenterFactory presenterFactory, GlobalUIRoot globalUIRoot)
        {
            _viewFactory = viewFactory;
            _presenterFactory = presenterFactory;
            _globalUIRoot = globalUIRoot;
        }

        public async UniTask InitializeAllAsync(CancellationToken cancelToken, IProgress<float> progress = null)
        {
            if (progress is ILabelableProgress<float> labelableProgress) labelableProgress?.SetLabel(LOAD_LABEL);

            LoadingScreenView loadingScreenView = await _viewFactory.CreateAsync<LoadingScreenView>(LOADING_SCREEN_VIEW_PATH, _globalUIRoot.LoadingScreenLayer, cancelToken);
            _loadingScreenPresenter = _presenterFactory.Create<LoadingScreenView, LoadingScreenPresenter>(loadingScreenView);
            await _loadingScreenPresenter.InitializeAsync(cancelToken, progress);
        }

        public async UniTask ShowLoadingScreenAsync(LoadingProgress trackedProgress, CancellationToken cancelToken)
        {
            if (_loadingScreenPresenter == null) throw new InvalidOperationException("trying to show loading screen before it was initialized");

            _loadingScreenPresenter.SetTrackedProgress(trackedProgress);
            await _loadingScreenPresenter.ShowAsync(cancelToken);
        }

        public async UniTask HideLoadingScreenAsync(CancellationToken cancelToken)
        {
            if (_loadingScreenPresenter == null) throw new InvalidOperationException("trying to hide loading screen before it was initialized");

            await _loadingScreenPresenter.HideAsync(cancelToken);
        }

        public void Dispose()
        {

        }
    }
}
