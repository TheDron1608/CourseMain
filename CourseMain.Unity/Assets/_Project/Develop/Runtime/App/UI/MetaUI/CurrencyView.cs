using _Project.Develop.Runtime.Infrastructure.UI.Views;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _Project.Develop.Runtime.App.UI.MetaUI
{
    public class CurrencyView : AbstractView
    {
        [SerializeField] private TextMeshProUGUI _label;
        [SerializeField] private Image _icon;

        public Sprite Icon
        {
            get => _icon.sprite;
            set => _icon.sprite = value;
        }

        public string Label
        {
            get => _label.text;
            set => _label.text = value;
        }
    }
}
