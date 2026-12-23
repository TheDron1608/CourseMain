using _Project.Develop.Runtime.App.Meta.Economy;
using _Project.Develop.Runtime.App.UI.MainMenu;
using _Project.Develop.Runtime.Infrastructure.UI.Presenters;
using _Project.Develop.Runtime.Infrastructure.UI.ViewManagement;
using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;

namespace _Project.Develop.Runtime.App.UI.MetaUI
{
    public class WalletPresenter : AbstractPresenter<WalletView>
    {
        const string CURRENCY_VIEW_PATH = "UI/Currency";

        private readonly IPresenterFactory _presenterFactory;
        private IViewFactory _viewFactory;

        public WalletPresenter(IViewFactory viewFactory, IPresenterFactory presenterFactory) : base(viewFactory)
        {
            _viewFactory = viewFactory;
            _presenterFactory = presenterFactory;
        }

        protected override async UniTask InitializeInternalAsync(CancellationToken cancelToken)
        {
            foreach (CurrencyId currency in typeof(CurrencyId).GetEnumValues())
            {
                CurrencyView currencyView = await _viewFactory.CreateAsync<CurrencyView>(CURRENCY_VIEW_PATH, View.CurrenciesContainer, cancelToken);

                CurrencyPresenter currencyPresenter = _presenterFactory.Create<CurrencyView, CurrencyPresenter, CurrencyId>(currencyView, currency);
                AddChildPresenter(currencyPresenter);
            }
        }
    }
}
