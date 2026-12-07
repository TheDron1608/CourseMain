using Cysharp.Threading.Tasks;
using System;
using System.Threading;

namespace _Project.Develop.Runtime.Infrastructure.DataManagement.Repository
{
    public interface IDataRepository
    {
        public UniTask<string> ReadAsync(string key, CancellationToken cancelToken, IProgress<float> progress = null);
        public UniTask<string> ReadBackupAsync(string key, CancellationToken cancelToken, IProgress<float> progress = null);
        public UniTask WriteAsync(string key, string value, IProgress<float> progress = null);
        public UniTask DeleteAsync(string key, IProgress<float> progress = null);
        public UniTask<bool> ExistsAsync(string key, CancellationToken cancelToken, IProgress<float> progress = null);
    }
}
