using System;

namespace _Project.Develop.Runtime.Infrastructure.DataManagement
{
    public class SavableDataAttribute : Attribute
    {
        public string Key { get; private set; }

        public SavableDataAttribute(string key)
        {
            Key = key;
        }
    }
}
