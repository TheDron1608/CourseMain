using _Project.Develop.Runtime.Infrastructure.UI.Views;

namespace _Project.Develop.Runtime.Infrastructure.UI.Presenters
{
    public interface IPresenterFactory
    {
        public TPresenter Create<TView, TPresenter>(TView view) where TView : class, IView where TPresenter : AbstractPresenter<TView>;
    }
}
