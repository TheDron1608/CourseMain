using UnityEngine;
using VContainer;

namespace Demos.RuntimeScope
{
    internal sealed class CubeColor : MonoBehaviour
    {
        private IButtonInput _input;
        private bool _wasPressed = false;

        public float V { get; private set; }

        [Inject]
        public void Construct(IButtonInput input)
        {
            _input = input;
        }

        public void Setup(float v)
        {
            V = v;
        }

        private void Update()
        {
            if (_input.IsPressed)
            {
                if (!_wasPressed)
                {
                    _wasPressed = true;
                    GetComponent<SpriteRenderer>().color = Color.HSVToRGB(Random.value, 1f, V);
                }
            }
            else
            {
                _wasPressed = false;
            }
        }
    }
}
