using System.Collections.Generic;
using UnityEngine;

namespace Demos.Registering
{
    internal sealed class SpaceInputClickLogger
    {
        private readonly IReadOnlyList<IButtonInput> _inputs;

        SpaceInputClickLogger(IReadOnlyList<IButtonInput> inputs)
        {
            _inputs = inputs;
        }

        public void LogAvaibleInputs()
        {
            foreach (var input in _inputs) Debug.Log(input.KeyName);
        }
    }
}
