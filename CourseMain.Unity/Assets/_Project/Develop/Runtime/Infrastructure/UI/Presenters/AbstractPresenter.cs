using _Project.Develop.Runtime.Infrastructure.Progress;
using _Project.Develop.Runtime.Infrastructure.UI.ViewManagement;
using _Project.Develop.Runtime.Infrastructure.UI.Views;
using Cysharp.Threading.Tasks;
using System;
using System.Threading;

namespace _Project.Develop.Runtime.Infrastructure.UI.Presenters
{
    public abstract class AbstractPresenter<TView> : IDisposable where TView : class, IView
    {
        const string INITIALIZING_VIEW_LABEL = "Inializing UI: ";

        private IViewFactory _factory;
        private CancellationTokenSource _disposeCancelToken = new();
        private bool _initialized = false;
        private bool _isShown = false;
        private bool _isBusy = false;

        protected TView View { get; private set; }

        protected AbstractPresenter(IViewFactory factory)
        {
            _factory = factory;
        }

        public CancellationToken DisposeCancelToken => _disposeCancelToken.Token;

        public void InitView(TView view)
        {
            if (View != null) throw new InvalidOperationException("view prop was already sat");
            View = view;
            OnViewIntialized(View);
        }

        public async UniTask InitializeAsync(CancellationToken cancelToken, IProgress<float> progress = null)
        {
            if (_initialized || _isBusy) return;
            if (View == null) throw new InvalidOperationException("view prop is not initialized, call InitView() before calling InitiliazeAsync()");

            if (progress is ILabelableProgress<float> labelableProgress) labelableProgress.SetLabel(INITIALIZING_VIEW_LABEL + View.GetViewName());

            _isBusy = true;
            try
            {
                using CancellationTokenSource linkedCancelToken = CancellationTokenSource.CreateLinkedTokenSource(cancelToken, DisposeCancelToken);

                View.Show();

                await InitializeInternalAsync(linkedCancelToken.Token);

                OnInitialize();

                _initialized = true;
            }
            finally
            {
                _isBusy = false;
            }
        }

        public async UniTask ShowAsync(CancellationToken cancelToken)
        {
            if (!_initialized || _isShown || _isBusy) return;

            _isBusy = true;
            try
            {
                using CancellationTokenSource linkedCancelToken = CancellationTokenSource.CreateLinkedTokenSource(cancelToken, DisposeCancelToken);

                await ShowInternalAsync(linkedCancelToken.Token);

                _initialized = true;
            }
            finally
            {
                _isBusy = false;
            }
        }

        public async UniTask HideAsync(CancellationToken cancelToken)
        {
            if (!_initialized || !_isShown || _isBusy) return;

            _isBusy = true;
            try
            {
                using CancellationTokenSource linkedCancelToken = CancellationTokenSource.CreateLinkedTokenSource(cancelToken, DisposeCancelToken);

                await HideInternalAsync(linkedCancelToken.Token);

                View.Hide();

                _initialized = true;
            }
            finally
            {
                _isBusy = false;
            }
        }

        public void Dispose()
        {
            try
            {
                _disposeCancelToken.Cancel();

                DisposeInternal();
            }
            finally
            {
                _factory.Release(View);
            }
        }


        protected virtual UniTask InitializeInternalAsync(CancellationToken cancelToken) => UniTask.CompletedTask;
        protected virtual UniTask ShowInternalAsync(CancellationToken cancelToken) => UniTask.CompletedTask;
        protected virtual UniTask HideInternalAsync(CancellationToken cancelToken) => UniTask.CompletedTask;
        protected virtual void DisposeInternal() { }
        protected virtual void OnViewIntialized(TView view) { }
        protected virtual void OnInitialize() { }
    }
}
