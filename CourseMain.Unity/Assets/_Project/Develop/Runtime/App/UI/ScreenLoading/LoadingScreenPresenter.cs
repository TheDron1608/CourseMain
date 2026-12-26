using _Project.Develop.Runtime.Infrastructure.Progress;
using _Project.Develop.Runtime.Infrastructure.UI.Presenters;
using _Project.Develop.Runtime.Infrastructure.UI.ViewManagement;
using Cysharp.Threading.Tasks;
using System;
using System.Threading;

namespace _Project.Develop.Runtime.App.UI.ScreenLoading
{
    public class LoadingScreenPresenter : AbstractPresenter<LoadingScreenView>
    {
        const string LOADING_TITLE = "LOADING";

        private LoadingProgress _trackedProgress = null;

        public LoadingScreenPresenter(IViewFactory viewFactory) : base(viewFactory)
        {
        }

        public void SetTrackedProgress(LoadingProgress trackedProgress)
        {
            _trackedProgress = trackedProgress;
        }

        protected override UniTask ShowInternalAsync(CancellationToken cancelToken)
        {
            if (_trackedProgress == null) throw new InvalidOperationException("trying to show loading screen with unassgnied tracked progress, call SetTrackedProgress() before every show");

            _trackedProgress.OnProgressChanged += UpdateLoadingvalue;
            UpdateLoadingvalue(_trackedProgress.CurrentProgress);

            return UniTask.CompletedTask;
        }

        protected override UniTask HideInternalAsync(CancellationToken cancelToken)
        {
            _trackedProgress.OnProgressChanged -= UpdateLoadingvalue;
            _trackedProgress = null;

            return UniTask.CompletedTask;
        }

        private void UpdateLoadingvalue(float value)
        {
            View.Label = $"{LOADING_TITLE}\n{_trackedProgress.LoadingLabel}... {(_trackedProgress.CurrentProgress * 100f).ToString("0")}%";
        }
    }
}
