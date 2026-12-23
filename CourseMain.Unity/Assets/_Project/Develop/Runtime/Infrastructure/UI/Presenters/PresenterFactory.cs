using _Project.Develop.Runtime.Infrastructure.UI.Views;
using VContainer;

namespace _Project.Develop.Runtime.Infrastructure.UI.Presenters
{
    public class PresenterFactory : IPresenterFactory
    {
        private readonly IObjectResolver _resolver;

        public PresenterFactory(IObjectResolver resolver)
        {
            _resolver = resolver;
        }

        public TPresenter Create<TView, TPresenter>(TView view) where TView : class, IView where TPresenter : AbstractPresenter<TView>
        {
            TPresenter presenter = _resolver.Resolve<TPresenter>();
            presenter.InitView(view);

            return presenter;
        }

        public TPresenter Create<TView, TPresenter, TParam>(TView view, TParam @params) where TView : class, IView where TPresenter : AbstractPresenter<TView, TParam>
        {
            TPresenter presenter = _resolver.Resolve<TPresenter>();
            presenter.InitView(view, @params);

            return presenter;
        }
    }
}
