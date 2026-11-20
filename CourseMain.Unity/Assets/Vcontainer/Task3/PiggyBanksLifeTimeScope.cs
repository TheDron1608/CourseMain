using VContainer.Unity;

namespace VContainer.Disposing
{
    internal sealed class PiggyBanksLifeTimeScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<PiggyBank>(Lifetime.Singleton);
            builder.Register<PiggyBankUser>(Lifetime.Singleton);
            builder.Register<PiggyBankReporter>(Lifetime.Singleton);
        }

        private void Start()
        {
            Container.Resolve<PiggyBankUser>().Collect();

            Container.Resolve<PiggyBankReporter>().Report();
        }
    }
}
