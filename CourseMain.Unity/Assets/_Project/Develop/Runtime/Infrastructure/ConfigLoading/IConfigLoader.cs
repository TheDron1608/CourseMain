using Cysharp.Threading.Tasks;
using System;
using System.Threading;

namespace _Project.Develop.Runtime.Infrastructure.ConfigLoading
{
    public interface IConfigLoader
    {
        public UniTask LoadAsync(Action<Type, object> loadCallback, CancellationToken cancelToken, IProgress<float> progress);
    }
}
