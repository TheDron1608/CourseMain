using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Demo.ExtMonoBeh
{
    internal sealed class WalletLifeTimeExtMonoBehScope : LifetimeScope
    {
        const int START_COINS = 5;

        [SerializeField] private WalletMonoBehInfo _info;

        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<Wallet>(Lifetime.Singleton).WithParameter(START_COINS);
            builder.RegisterComponent(_info);
            builder.RegisterEntryPoint<WalletMonoBehInfoReporter>(Lifetime.Singleton);
        }
    }
}
