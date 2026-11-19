
using UnityEngine.InputSystem;

namespace Demos.Registering
{
    internal sealed class ShiftInput : IButtonInput
    {
        public bool IsPressed => Keyboard.current?.leftShiftKey.isPressed ?? false;

        public string KeyName => Keyboard.current?.shiftKey.displayName ?? "no keyboard";
    }
}
