using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;

namespace _Project.Develop.Runtime.Infrastructure.ResourceLoading
{
    public class ResourcesLoader : IResourceLoader
    {
        public async UniTask<T> LoadResourceAsync<T>(string key, CancellationToken cancelToken) where T : class
        {
            return 
                await Resources.LoadAsync(key, typeof(T)).ToUniTask(cancellationToken: cancelToken) as T
                ?? throw new InvalidOperationException("not found resource for key: " + key);
        }

        public async UniTask ReleaseResourceAsync<T>(string key) where T : class
        {
            
        }
    }
}
