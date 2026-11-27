using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;

namespace UniTaskTest
{
    [Serializable]
    public class LoadingObject
    {
        [SerializeField] private float _loadTime = 0.5f;
        [SerializeField] private string _name;

        public async UniTask<string> LoadAsync(CancellationToken cancelToken)
        {
            Debug.Log("loading " + _name);
            await UniTask.Delay(TimeSpan.FromSeconds(_loadTime), cancellationToken: cancelToken);
            Debug.Log("Loaded " + _name);
            return _name;
        }
    }
}