using System;

namespace _Project.Develop.Runtime.Infrastructure.Utils.ReactiveProps
{
    public interface IReadOnlyReactiveProp<T>
    {
        public T Value { get; }
        public IDisposable SubscribeToValueChange(Action<T> onValueChanged);
        public IDisposable SubscribeToValueChange(Action<T> onValueChanged, Action<T> onValueInitialized);
    }
}
