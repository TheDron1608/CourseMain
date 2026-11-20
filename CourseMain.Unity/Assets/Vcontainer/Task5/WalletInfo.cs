using UnityEngine;
using VContainer.Unity;

namespace Demo.Args
{
    [CreateAssetMenu(fileName = "WalletInfo", menuName = "Demos/Task5/WalletInfo")]
    internal sealed class WalletInfo : ScriptableObject
    {
        [field: SerializeField] public int StartCoins { get; private set; }
    }
}
