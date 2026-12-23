using PrimeTween;
using TMPro;
using Unity.Mathematics;
using UnityEngine;

namespace _Project.Develop.Runtime.Infrastructure.UI.Views.CommonViews
{
    public class CountingEffectView : AbstractView
    {
        const float COUNT_DURATION = 0.5f;
        const float PUNCH_STREIGHT = 0.25f;
        const float PUNCH_DURATION = 0.3f;

        [SerializeField] private TextMeshProUGUI _text;

        private Tween _countingEffect;
        private Tween _punchEffect;

        private int _currentValue = 0;

        public void SetValueInstantly(int value)
        {
            _countingEffect.Stop();
            SetDisplatedValue(value);
        }

        public void SetValueAnimated(int value)
        {
            if (!isActiveAndEnabled)
            {
                SetValueInstantly(value);
                return;
            }

            _countingEffect.Stop();
            _countingEffect = Tween.Custom(
                target: this,
                startValue: _currentValue,
                endValue: value,
                duration: COUNT_DURATION,
                onValueChange: (view, val) => view.SetDisplatedValue((int)math.round(val)),
                useUnscaledTime: true
                );

            if (value > _currentValue || true)
            {
                _punchEffect.Complete();
                _punchEffect = Tween.PunchScale(_text.transform, Vector3.one * PUNCH_STREIGHT, PUNCH_DURATION);
            }
        }

        private void SetDisplatedValue(int value)
        {
            _currentValue = value;
            _text.text = value.ToString();
        }

        public override void Hide()
        {
            base.Hide();

            _countingEffect.Complete();
            _punchEffect.Complete();
        }
    }
}
