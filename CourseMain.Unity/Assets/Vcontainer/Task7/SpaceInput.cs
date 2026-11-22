
using UnityEngine.InputSystem;

namespace Demos.RuntimeScope
{
    internal sealed class SpaceInput : IButtonInput
    {
        public bool IsPressed => Keyboard.current?.spaceKey.isPressed ?? false;
        public string KeyName => Keyboard.current?.spaceKey.displayName ?? "no keyboard";
    }
}
