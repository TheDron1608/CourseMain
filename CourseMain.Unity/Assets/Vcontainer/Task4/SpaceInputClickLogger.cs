using System.Collections.Generic;
using UnityEngine;
using VContainer.Unity;

namespace Demos.LifeCycle
{
    internal sealed class SpaceInputClickLogger : IFixedTickable
    {
        private readonly IReadOnlyList<IButtonInput> _inputs;

        public SpaceInputClickLogger(IReadOnlyList<IButtonInput> inputs)
        {
            _inputs = inputs;
        }

        public void FixedTick()
        {
            foreach (var input in _inputs)
            {
                if (input.IsPressed) Debug.Log($"clicked: {input.KeyName}");
            }
        }

        public void LogAvaibleInputs()
        {
            foreach (var input in _inputs) Debug.Log(input.KeyName);
        }
    }
}
