using _Project.Develop.Runtime.Infrastructure.UI.Views;
using _Project.Develop.Runtime.Infrastructure.UI.Views.CommonViews;
using UnityEngine;

namespace _Project.Develop.Runtime.App.UI.MainMenu
{
    public sealed class MainMenuView : AbstractView
    {
        [field: SerializeField] public ButtonView StartButton { get; private set; }

        public void SetInteractable(bool value)
        {
            StartButton.SetInateractable(value);
        }
    }
}
