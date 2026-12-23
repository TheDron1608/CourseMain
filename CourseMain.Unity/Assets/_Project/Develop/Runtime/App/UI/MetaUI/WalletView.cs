using _Project.Develop.Runtime.Infrastructure.UI.Views;
using UnityEngine;

namespace _Project.Develop.Runtime.App.UI.MetaUI
{
    public class WalletView : AbstractView
    {
        [field: SerializeField] public RectTransform CurrenciesContainer { get; private set; }
    }
}
