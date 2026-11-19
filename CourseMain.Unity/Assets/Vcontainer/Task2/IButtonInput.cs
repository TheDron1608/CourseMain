namespace Demos.Registering
{
    internal interface IButtonInput
    {
        public bool IsPressed { get; }
        public string KeyName { get; }
    }
}
