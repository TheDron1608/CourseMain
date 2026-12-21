using Cysharp.Threading.Tasks;
using System;
using System.Threading;

namespace _Project.Develop.Runtime.Infrastructure.UI.Coordinators
{
    public interface ICoordinator : IDisposable
    {
        public UniTask InitializeAllAsync(CancellationToken cancelToken, IProgress<float> progress = null);
    }
}
