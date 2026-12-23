using _Project.Develop.Runtime.Infrastructure.UI.Views;
using _Project.Develop.Runtime.Infrastructure.UI.Views.CommonViews;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _Project.Develop.Runtime.App.UI.MetaUI
{
    public class CurrencyView : AbstractView
    {
        [field: SerializeField] public CountingEffectView AmountCounterView { get; private set; }
        [SerializeField] private Image _icon;

        public Sprite Icon
        {
            get => _icon.sprite;
            set => _icon.sprite = value;
        }
    }
}
