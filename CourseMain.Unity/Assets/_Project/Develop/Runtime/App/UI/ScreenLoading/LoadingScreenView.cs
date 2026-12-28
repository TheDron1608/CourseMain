using _Project.Develop.Runtime.Infrastructure.UI.Views;
using PrimeTween;
using TMPro;
using UnityEngine;

namespace _Project.Develop.Runtime.App.UI.ScreenLoading
{
    public class LoadingScreenView : AbstractView
    {
        const float ANIMATION_DURATION = .25f;

        [SerializeField] private TextMeshProUGUI _label;
        [SerializeField] private CanvasGroup _canvasGroup;
        public string Label
        {
            get => _label.text;
            set => _label.text = value;
        }

        public override void Show()
        {
            base.Show();
            _canvasGroup.alpha = 0f;
        }

        public Sequence CreateShowAnimation()
        {
            return Sequence.Create(useUnscaledTime: true).Group(
                Tween.Alpha(
                    _canvasGroup,
                    1f,
                    ANIMATION_DURATION,
                    useUnscaledTime: true
                    )
                );
        }

        public Sequence CreateHideAnimation()
        {
            return Sequence.Create(useUnscaledTime: true).Group(
                Tween.Alpha(
                    _canvasGroup,
                    0f,
                    ANIMATION_DURATION,
                    useUnscaledTime: true
                    )
                );
        }
    }
}
