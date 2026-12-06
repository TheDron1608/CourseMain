using Cysharp.Threading.Tasks;
using System.Threading;

namespace _Project.Develop.Runtime.Infrastructure.DataManagement.Repository
{
    public interface IDataRepository
    {
        public UniTask<string> ReadAsync(string key, CancellationToken cancelToken);
        public UniTask WriteAsync(string key, string value);
        public UniTask DeleteAsync(string key);
        public UniTask<bool> ExistsAsync(string key, CancellationToken cancelToken);
    }
}
