using System;

namespace _Project.Develop.Runtime.Infrastructure.Progress
{
    public interface ILabelableProgress<T> : IProgress<T>
    {
        public void SetLabel(string label);
    }
}
