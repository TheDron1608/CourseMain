using _Project.Develop.Runtime.Infrastructure.UI.Views;
using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;

namespace _Project.Develop.Runtime.Infrastructure.UI.ViewManagement
{
    public interface IViewFactory
    {
        public UniTask<T> CreateAsync<T>(string key, Transform parent, CancellationToken cancelToken = default) where T : class, IView;
        public void Release(IView element);
    }
}
