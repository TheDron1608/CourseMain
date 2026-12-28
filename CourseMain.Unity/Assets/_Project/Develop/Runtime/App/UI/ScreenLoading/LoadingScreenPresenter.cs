using _Project.Develop.Runtime.Infrastructure.Progress;
using _Project.Develop.Runtime.Infrastructure.UI.Presenters;
using _Project.Develop.Runtime.Infrastructure.UI.ViewManagement;
using _Project.Develop.Runtime.Infrastructure.Utils.Tweens;
using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace _Project.Develop.Runtime.App.UI.ScreenLoading
{
    public class LoadingScreenPresenter : AbstractPresenter<LoadingScreenView>
    {
        const string LOADING_TITLE = "LOADING";

        private LoadingProgress _trackedProgress = null;
        private UniTask _currentViewAnimation;

        public LoadingScreenPresenter(IViewFactory viewFactory) : base(viewFactory)
        {
        }

        public void SetTrackedProgress(LoadingProgress trackedProgress)
        {
            _trackedProgress = trackedProgress;
        }

        protected override async UniTask ShowInternalAsync(CancellationToken cancelToken)
        {
            if (_trackedProgress == null) throw new InvalidOperationException("trying to show loading screen with unassgnied tracked progress, call SetTrackedProgress() before every show");

            _trackedProgress.OnProgressChanged += UpdateLoadingvalue;
            UpdateLoadingvalue(_trackedProgress.CurrentProgress);

            try
            {
                await View.CreateShowAnimation().ToUniTask(true, cancelToken);
            }
            catch (OperationCanceledException) { Debug.Log("show canceled"); }
        }

        protected override async UniTask HideInternalAsync(CancellationToken cancelToken)
        {
            _trackedProgress.OnProgressChanged -= UpdateLoadingvalue;
            _trackedProgress = null;

            try
            {
                await View.CreateHideAnimation().ToUniTask(true, cancelToken);
            }
            catch (OperationCanceledException) { Debug.Log("hide canceled"); }
        }

        private void UpdateLoadingvalue(float value)
        {
            if (_trackedProgress.LoadingLabel != default)
            {
                View.Label = $"{LOADING_TITLE}\n{_trackedProgress.LoadingLabel}... {(_trackedProgress.CurrentProgress * 100f).ToString("0")}%";
            }
            else
            {
                View.Label = LOADING_TITLE;
            }
        }
    }
}
