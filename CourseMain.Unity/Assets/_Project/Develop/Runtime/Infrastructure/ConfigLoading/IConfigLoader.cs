using System;

namespace _Project.Develop.Runtime.Infrastructure.ConfigLoading
{
    public interface IConfigLoader
    {
        public void Load(Action<Type, object> loadCallback);
    }
}
