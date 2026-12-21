using System;
using UnityEngine;
using UnityEngine.UI;

namespace _Project.Develop.Runtime.Infrastructure.UI.Views.CommonViews
{
    public class ButtonView : AbstractView
    {
        public event Action OnClick;

        [SerializeField] private Button _button;

        public void SetInateractable(bool value)
        {
            _button.interactable = value;
        }

        private void Awake()
        {
            _button.onClick.AddListener(() => OnClick?.Invoke());
        }
    }
}
