using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Demo.Args
{
    internal sealed class WalletLifeTimeScope : LifetimeScope
    {
        const int START_COINS = 100;

        [SerializeField] private WalletInfo _walletInfo;

        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterInstance(_walletInfo);
            builder.Register<Wallet>(Lifetime.Singleton);
            builder.RegisterEntryPoint<WalletReporter>(Lifetime.Singleton);
        }
    }
}
