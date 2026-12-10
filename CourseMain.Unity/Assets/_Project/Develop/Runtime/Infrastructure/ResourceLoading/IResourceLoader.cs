using Cysharp.Threading.Tasks;
using System.Threading;

namespace _Project.Develop.Runtime.Infrastructure.ResourceLoading
{
    public interface IResourceLoader
    {
        public UniTask<T> LoadResourceAsync<T>(string key, CancellationToken cancelToken) where T : class;
        public UniTask ReleaseResourceAsync<T>(string key) where T : class;
    }
}
