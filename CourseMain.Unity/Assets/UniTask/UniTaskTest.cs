using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UniTaskTest
{
    public class UniTaskTest : MonoBehaviour
    {
        [SerializeField] private List<LoadingObject> _loadObjs = new();
        private CancellationTokenSource _cancelTS;

        private void Update()
        {
            if (Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                Debug.Log("cancel");
                _cancelTS.Cancel();
            }
        }

        private async void Start()
        {
            LoadObjs().Forget();
        }

        private async UniTaskVoid LoadObjs()
        {
            _cancelTS = new();
            using CancellationTokenSource linkedToken = CancellationTokenSource.CreateLinkedTokenSource(_cancelTS.Token, destroyCancellationToken);

            UniTask<string[]> asyncLoading = UniTask.WhenAll(_loadObjs.Select(e => e.LoadAsync(linkedToken.Token)));
            try
            {
                Debug.Log("success loaded all items: " + (await asyncLoading).Length);
            }
            catch (OperationCanceledException e)
            {
                Debug.Log("suspended loading");
            }
        }

        private void OnDestroy()
        {
            _cancelTS?.Cancel();
            _cancelTS?.Dispose();
        }
    }
}