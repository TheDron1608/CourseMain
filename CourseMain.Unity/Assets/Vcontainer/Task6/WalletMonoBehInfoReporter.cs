using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Demo.ExtMonoBeh
{
    internal sealed class WalletMonoBehInfoReporter : IStartable
    {
        private WalletMonoBehInfo _info;

        public WalletMonoBehInfoReporter(WalletMonoBehInfo info)
        {
            _info = info;
        }

        public void Start()
        {
            Debug.Log("code: " + _info.Code);
        }
    }
}
