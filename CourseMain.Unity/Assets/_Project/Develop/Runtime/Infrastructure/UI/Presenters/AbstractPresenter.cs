using _Project.Develop.Runtime.Infrastructure.Progress;
using _Project.Develop.Runtime.Infrastructure.UI.ViewManagement;
using _Project.Develop.Runtime.Infrastructure.UI.Views;
using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Threading;

namespace _Project.Develop.Runtime.Infrastructure.UI.Presenters
{
    public abstract class AbstractPresenter : IDisposable
    {
        const string INITIALIZING_VIEW_LABEL = "Inializing UI: ";

        protected IViewFactory ViewFactory;

        private CancellationTokenSource _disposeCancelToken = new();
        private bool _initialized = false;
        private bool _isShown = false;
        private bool _isBusy = false;
        private List<AbstractPresenter> _childPresenters = new();
        private AbstractPresenter _parentPresenter = null;

        private IView _view;

        protected AbstractPresenter(IViewFactory viewFactory)
        {
            ViewFactory = viewFactory;
        }

        public void AddChildPresenter(AbstractPresenter child)
        {
            if (child._parentPresenter != null) throw new InvalidOperationException("tried to attach child presenter wich already has parent presenter");
            _childPresenters.Add(child);
            child._parentPresenter = this;
        }

        public CancellationToken DisposeCancelToken => _disposeCancelToken.Token;

        public void InitView(IView view)
        {
            if (_view != null) throw new InvalidOperationException("view prop was already sat");
            _view = view;
            OnViewIntialized(_view);
        }

        public async UniTask InitializeAsync(CancellationToken cancelToken, IProgress<float> progress = null)
        {
            if (_initialized || _isBusy) return;
            if (_view == null) throw new InvalidOperationException("view prop is not initialized, call InitView() before calling InitiliazeAsync()");

            if (progress is ILabelableProgress<float> labelableProgress) labelableProgress.SetLabel(INITIALIZING_VIEW_LABEL + _view.GetViewName());

            _isBusy = true;
            try
            {
                using CancellationTokenSource linkedCancelToken = CancellationTokenSource.CreateLinkedTokenSource(cancelToken, DisposeCancelToken);

                _view.Show();

                await InitializeInternalAsync(linkedCancelToken.Token);
                OnInitialize();

                UniTask[] tasks = new UniTask[_childPresenters.Count];
                for (int i = 0; i < _childPresenters.Count; i++) tasks[i] = _childPresenters[i].InitializeAsync(cancelToken);
                await UniTask.WhenAll(tasks);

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
                _view.Show();

                UniTask[] tasks = new UniTask[_childPresenters.Count];
                for (int i = 0; i < _childPresenters.Count; i++) tasks[i] = _childPresenters[i].ShowAsync(cancelToken);
                await UniTask.WhenAll(tasks);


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
                _view.Hide();

                UniTask[] tasks = new UniTask[_childPresenters.Count];
                for (int i = 0; i < _childPresenters.Count; i++) tasks[i] = _childPresenters[i].HideAsync(cancelToken);
                await UniTask.WhenAll(tasks);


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
                _parentPresenter?._childPresenters.Remove(this as AbstractPresenter<IView>);
                while (_childPresenters.Count > 0)
                {
                    _childPresenters[0].Dispose();
                }

                _disposeCancelToken.Cancel();

                DisposeInternal();
            }
            finally
            {
                ViewFactory.Release(_view);
            }
        }


        protected virtual UniTask InitializeInternalAsync(CancellationToken cancelToken) => UniTask.CompletedTask;
        protected virtual UniTask ShowInternalAsync(CancellationToken cancelToken) => UniTask.CompletedTask;
        protected virtual UniTask HideInternalAsync(CancellationToken cancelToken) => UniTask.CompletedTask;
        protected virtual void DisposeInternal() { }
        protected virtual void OnViewIntialized(IView view) { }
        protected virtual void OnInitialize() { }
    }



    public abstract class AbstractPresenter<TView> : AbstractPresenter where TView : class, IView
    {
        protected TView View { get; private set; }

        protected AbstractPresenter(IViewFactory viewFactory) : base(viewFactory)
        {

        }

        protected sealed override void OnViewIntialized(IView view)
        {
            View = view as TView ?? throw new InvalidOperationException($"failed conver types: ${view.GetType().Name} -> {View.GetType().Name}");
            OnViewInitialized(View);
        }

        protected virtual void OnViewInitialized(TView view)
        {

        }
    }




    public class AbstractPresenter<TView, TParams> : AbstractPresenter<TView> where TView : class, IView
    {
        protected TParams Params { get; private set; }

        public AbstractPresenter(IViewFactory viewFactory) : base(viewFactory)
        {
        }

        public void InitView(TView view, TParams @params)
        {
            Params = @params;
            InitView(view);
        }
    }
}
