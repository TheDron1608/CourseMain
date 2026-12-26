using _Project.Develop.Runtime.Infrastructure.UI.Views;
using TMPro;
using UnityEngine;

namespace _Project.Develop.Runtime.App.UI.ScreenLoading
{
    public class LoadingScreenView : AbstractView
    {
        [SerializeField] private TextMeshProUGUI _label;
        public string Label
        {
            get => _label.text;
            set => _label.text = value;
        }
    }
}
