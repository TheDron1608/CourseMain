
using UnityEngine.InputSystem;

namespace Demos.LifeCycle
{
    internal sealed class ShiftInput : IButtonInput
    {
        public bool IsPressed => Keyboard.current?.leftShiftKey.isPressed ?? false;

        public string KeyName => Keyboard.current?.shiftKey.displayName ?? "no keyboard";
    }
}
