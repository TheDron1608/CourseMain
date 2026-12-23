using System;
using System.Collections.Generic;
using UnityEngine;

namespace _Project.Develop.Runtime.Infrastructure.Utils.ReactiveProps
{
    public class ReactiveProp<T> : IReadOnlyReactiveProp<T>
    {
        private T _value;
        private IEqualityComparer<T> _comparer;
        private Action<T> _onValueChangedActions;

        public ReactiveProp(T startValue, IEqualityComparer<T> comparer = null)
        {
            _comparer = comparer ?? EqualityComparer<T>.Default;
            Value = startValue;
        }

        public T Value
        {
            get => _value;
            set
            {
                if (!_comparer.Equals(_value, value))
                {
                    _value = value;
                    _onValueChangedActions?.Invoke(_value);
                }
            }
        }

        public IDisposable SubscribeToValueChange(Action<T> onValueChanged)
        {
            _onValueChangedActions += onValueChanged;
            onValueChanged(_value);
            return new ValueChangedSubscription(onValueChanged, this);
        }

        public IDisposable SubscribeToValueChange(Action<T> onValueChanged, Action<T> onValueInitialized)
        {
            _onValueChangedActions += onValueChanged;
            onValueInitialized(_value);
            return new ValueChangedSubscription(onValueChanged, this);
        }

        private class ValueChangedSubscription : IDisposable
        {
            private Action<T> _action;
            private ReactiveProp<T> _owner;

            public ValueChangedSubscription(Action<T> action, ReactiveProp<T> owner)
            {
                _action = action;
                _owner = owner;
            }

            public void Dispose()
            {
                _owner._onValueChangedActions -= _action;
            }
        }
    }
}
