using _Project.Develop.Runtime.App.Meta.Economy;
using _Project.Develop.Runtime.App.UI.MetaUI;
using _Project.Develop.Runtime.Infrastructure.UI.Presenters;
using _Project.Develop.Runtime.Infrastructure.UI.ViewManagement;
using System;

namespace _Project.Develop.Runtime.App.UI.MainMenu
{
    public class CurrencyPresenter : AbstractPresenter<CurrencyView, CurrencyId>
    {
        private readonly WalletManager _wallet;
        private IDisposable _ballanceChangeSubscription;

        public CurrencyPresenter(IViewFactory factory, WalletManager wallet) : base(factory)
        {
            _wallet = wallet;
        }
           

        protected override void OnViewInitialized(CurrencyView view)
        {
            _ballanceChangeSubscription = _wallet.GetBallance(Params).SubscribeToValueChange(
                e => view.AmountCounterView.SetValueAnimated(e), 
                e => view.AmountCounterView.SetValueInstantly(e)
                );

        }

        protected override void DisposeInternal()
        {
            _ballanceChangeSubscription?.Dispose();
        }
    }
}
