using _Project.Develop.Runtime.Infrastructure.ResourceLoading;
using _Project.Develop.Runtime.Infrastructure.UI.Views;
using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace _Project.Develop.Runtime.Infrastructure.UI.ViewManagement
{
    public sealed class ViewFactory : IViewFactory
    {
        private readonly Dictionary<IView, string> _createdUIs = new();

        private readonly IResourceLoader _loader;
        private readonly IObjectResolver _resolver;

        public ViewFactory(IResourceLoader loader, IObjectResolver resolver)
        {
            _loader = loader;
            _resolver = resolver;
        }

        public async UniTask<T> CreateAsync<T>(string key, Transform parent, CancellationToken cancelToken = default) where T : class, IView
        {
            GameObject prefab = await _loader.LoadResourceAsync<GameObject>(key, cancelToken);
            if (prefab == null) throw new InvalidOperationException("not found prefab for key: " + key);
            cancelToken.ThrowIfCancellationRequested();

            T result = _resolver.Instantiate(prefab, parent)?.GetComponent<T>() ?? throw new InvalidOperationException("failed create GO and get component of type " + typeof(T));

            _createdUIs[result] = key;

            return result;
        }

        public void Release(IView element)
        {
            if (_createdUIs.TryGetValue(element, out string key))
            {
                if (element is MonoBehaviour monoBehElement && !monoBehElement.gameObject.IsDestroying())
                {
                    GameObject.Destroy(monoBehElement.gameObject);
                }

                _createdUIs.Remove(element);

                _loader.ReleaseResource<IView>(key);
            }
        }
    }
}
